using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class MergeBankruptcyTractsReact : RequestHandler<MergeBankruptcyTractsReact.Request, ReactResponseListModel<TractPropertyAccountListItemReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public MergeBankruptcyTractsReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private ReactResponseListModel<TractPropertyAccountListItemReactModel> Merge(BankruptcyCase bankruptcyCase, ICollection<int> propertyAccountsIds, string legalDescription)
        {
            var alert = DoMerge(bankruptcyCase, propertyAccountsIds, legalDescription);

            if (!alert.IsSuccess())
            {
                return new ReactResponseListModel<TractPropertyAccountListItemReactModel>(null, alert);
            }
            var list = GetBankruptcyTractsMergeViewReact.Edit(bankruptcyCase);
            return new ReactResponseListModel<TractPropertyAccountListItemReactModel>(list, Alert.Success("Bankruptcy Tracts were successfully merged"));
        }

        private Alert DoMerge(BankruptcyCase bankruptcyCase, ICollection<int> itemIds, string legalDescription)
        {
            var propertyAccounts = bankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => itemIds.Contains(x.Id))
                .ToList();

            if (!propertyAccounts.Any())
            {
                return Alert.Failure("No Property Accounts to merge");
            }

            var bankruptcyTracts = propertyAccounts.Select(x => x.BankruptcyTract).ToHashSet();

            if (bankruptcyTracts.Count == 1)
            {
                return Alert.Failure("Cannot Merge property accounts within the same bankruptcy tract.");
            }

            foreach (var bankruptcyTract in bankruptcyTracts)
            {
                var duplicates = bankruptcyTract.BankruptcyPropertyAccounts.Select(x => x.AccountNumber.TrimStart('0')).GroupBy(x => x).Where(grp => grp.Count() > 1).ToList();
                if (!duplicates.Any())
                {
                    continue;
                }

                var selectedPropertyAccountNumbersOnTheTract = propertyAccounts.Where(x => x.BankruptcyTract.Id == bankruptcyTract.Id).Select(x => x.AccountNumber.TrimStart('0')).ToList();
                foreach (var duplicate in duplicates)
                {
                    if (!selectedPropertyAccountNumbersOnTheTract.Contains(duplicate.Key))
                    {
                        continue;
                    }

                    if (selectedPropertyAccountNumbersOnTheTract.Count(x => x == duplicate.Key) != duplicate.Count())
                    {
                        return Alert.Failure($"Cannot split Account Number {duplicate.Key} into multiple tracts");
                    }
                }
            }

            var mergedTractAccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleBankruptcyPropertyAccounts.Request(propertyAccounts)).Result;
            if (bankruptcyCase.BankruptcyTracts.Select(x => x.AccountNumber).Any(x => x == mergedTractAccountNumber))
            {
                return Alert.Failure($"Bankruptcy Tract cannot be merged. Newly formed bankruptcy tract would have duplicate Account Numbers: {mergedTractAccountNumber}");
            }

            //unreference property accounts from existing tracts
            propertyAccounts.ForEach(x => x.BankruptcyTract.BankruptcyPropertyAccounts.Remove(x));

            var mergedTract = _mediator.Send(new ConvertToBankruptcyCaseTract.Request(propertyAccounts)).Result;

            mergedTract.LegalDescription = legalDescription;
            var lowestDisplayOrderNumber = bankruptcyTracts.OrderBy(x => x.DisplayOrderNumber).FirstOrDefault()?.DisplayOrderNumber ?? 0;

            var bankruptcyTractWithNoAccounts = bankruptcyTracts.Where(x => !x.BankruptcyPropertyAccounts.Any()).ToList();

            //Remove existing tracts
            foreach (var bankruptcyTract in bankruptcyTractWithNoAccounts)
            {
                var deleteAlert = _saveService.Delete<BankruptcyTract>(bankruptcyTract.Id);
                bankruptcyCase.BankruptcyTracts.Remove(bankruptcyTract);

                if (!deleteAlert.IsSuccess())
                {
                    return deleteAlert;
                }
            }

            // Rename remaining tracts that were affected by the merge
            var bankruptcyTractWithAccounts = bankruptcyTracts.Where(x => x.BankruptcyPropertyAccounts.Any()).ToList();
            bankruptcyTractWithAccounts.ForEach(x => x.AccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleBankruptcyPropertyAccounts.Request(x.BankruptcyPropertyAccounts)).Result);

            var mergedTractDisplayOrderNumber = lowestDisplayOrderNumber <= 0 ? 1 : lowestDisplayOrderNumber;

            // Add merged tract
            bankruptcyCase.BankruptcyTracts.Add(mergedTract);
            mergedTract.DisplayOrderNumber = mergedTractDisplayOrderNumber;
            bankruptcyCase.BankruptcyTracts.Where(x => x.DisplayOrderNumber >= mergedTractDisplayOrderNumber && x.Id != mergedTract.Id).ForEach(x => x.DisplayOrderNumber = x.DisplayOrderNumber + 1);

            var alert = _mediator.SaveToSqlServer(mergedTract);
            if (alert.IsSuccess())
            {
                _mediator.SaveToSqlServer(bankruptcyCase);
            }

            return alert;
        }

        protected override ReactResponseListModel<TractPropertyAccountListItemReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<TractPropertyAccountListItemReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked
            
            var propertyAccountsIds = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(id); // checked
                propertyAccountsIds.Add(bankruptcyPropertyAccount.Id);
            }

            return Merge(bankruptcyCase, propertyAccountsIds, request.PropertyDescription);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<TractPropertyAccountListItemReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount)), ValidationFieldLabel("Property Account")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
            [TsNull, CanBeNull]
            public string PropertyDescription { get; set; }
        }
    }
}