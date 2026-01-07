using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class SplitBankruptcyTractReact : RequestHandler<SplitBankruptcyTractReact.Request, Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SplitBankruptcyTractReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<IList<TractPropertyAccountListItemReactModel>, Alert> Split([NotNull] BankruptcyTract bankruptcyTract, [NotNull] ICollection<int> itemIds)
        {
            if (bankruptcyTract.Inactive)
            {
                return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(new List<TractPropertyAccountListItemReactModel>(), Alert.Failure("The Tract is inactive. It cannot be split."));
            }

            if (!itemIds.Any())
            {
                return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(new List<TractPropertyAccountListItemReactModel>(), Alert.Failure("No Property Accounts selected to split."));
            }

            if (bankruptcyTract.BankruptcyPropertyAccounts.Count == 1)
            {
                return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(new List<TractPropertyAccountListItemReactModel>(), Alert.Failure("There is only one Property Account. There is no need to split it."));
            }

            var selectedPropertyAccounts = bankruptcyTract.BankruptcyPropertyAccounts.Where(x => itemIds.Contains(x.Id)).ToList();

            var duplicateAccountNumberGroups = bankruptcyTract.BankruptcyPropertyAccounts.Select(x => x.AccountNumber).GroupBy(x => x).Where(grp => grp.Count() > 1).ToList();
            if (duplicateAccountNumberGroups.Any()) // make sure we're not going to end up with property accounts that have the same account number on different tracts
            {
                var selectedPropertyAccountNumbersOnTheTract = selectedPropertyAccounts.Select(x => x.AccountNumber).ToList(); // keep duplicates for count check below
                foreach (var duplicateAccountNumber in duplicateAccountNumberGroups)
                {
                    if (!selectedPropertyAccountNumbersOnTheTract.Contains(duplicateAccountNumber.Key))
                    {
                        continue;
                    }

                    if (selectedPropertyAccountNumbersOnTheTract.Count(x => x == duplicateAccountNumber.Key) != duplicateAccountNumber.Count()) // have to move them all or none
                    {
                        return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(new List<TractPropertyAccountListItemReactModel>(), Alert.Failure($"Cannot split Property Accounts with the same Account Number {duplicateAccountNumber.Key} into separate Tracts."));
                    }
                }
            }

            if (selectedPropertyAccounts.Count == bankruptcyTract.BankruptcyPropertyAccounts.Count)
            {
                selectedPropertyAccounts.RemoveAt(0);
            }

            if (!selectedPropertyAccounts.Any())
            {
                return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(new List<TractPropertyAccountListItemReactModel>(), Alert.Failure("No Property Accounts to split."));
            }

            var bankruptcyCase = _mediator.TryGetBankruptcyCase(bankruptcyTract.BankruptcyCase.Id);
            var notification = Notification.Empty;
            var splitTractList = new List<TractPropertyAccountListItemReactModel>();
            foreach (var propertyAccountGroup in selectedPropertyAccounts.GroupBy(x => x.AccountNumber).ToList())
            {
                propertyAccountGroup.ForEach(x => bankruptcyTract.BankruptcyPropertyAccounts.Remove(x));
                var splitTract = _mediator.Send(new ConvertToBankruptcyCaseTract.Request(propertyAccountGroup.ToList())).Result;
                splitTract.LegalDescription = bankruptcyTract.LegalDescription;
                splitTract.SitusAddress = bankruptcyTract.SitusAddress;
                splitTract.AccountType = bankruptcyTract.AccountType;
                splitTract.AssessedName = bankruptcyTract.AssessedName;
                bankruptcyCase?.BankruptcyTracts.Add(splitTract);
                splitTract.DisplayOrderNumber = bankruptcyTract.DisplayOrderNumber;
                notification = _mediator.SaveToSqlServer(splitTract).ToNotification();
                if (!notification.IsValid)
                {
                    break;
                }

                propertyAccountGroup.ForEach(x => splitTractList.Add(new TractPropertyAccountListItemReactModel
                {
                    Id = x.Id.ToString(),
                    AccountNumber = x.AccountNumber,
                    GeoNumber = x.GeoNumber ?? "",
                    Jurisdiction = new KeyAndDescriptionReactModel(x.Jurisdiction),
                    TractAccountNumber = splitTract.AccountNumber,
                    TractId = splitTract.Id.ToString()
                }));
            }

            if (notification.IsValid)
            {
                bankruptcyTract.AccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleBankruptcyPropertyAccounts.Request(bankruptcyTract.BankruptcyPropertyAccounts)).Result;
                _mediator.SaveToSqlServer(bankruptcyTract);
                bankruptcyCase?.BankruptcyTracts.NormalizeDisplayOrderNumbers();
                bankruptcyTract.BankruptcyPropertyAccounts.ForEach(x => splitTractList.Add(new TractPropertyAccountListItemReactModel
                {
                    Id = x.Id.ToString(),
                    AccountNumber = x.AccountNumber,
                    GeoNumber = x.GeoNumber ?? "",
                    Jurisdiction = new KeyAndDescriptionReactModel(x.Jurisdiction),
                    TractAccountNumber = bankruptcyTract.AccountNumber,
                    TractDisplayOrderNumber = bankruptcyTract.DisplayOrderNumber.ToString(),
                    TractId = bankruptcyTract.Id.ToString()
                }));

                splitTractList.ForEach(x =>
                {
                    if (bankruptcyCase?.BankruptcyTracts.Any(y => y.Id.ToString() == x.TractId) ?? false)
                    {
                        x.TractDisplayOrderNumber = (bankruptcyCase.BankruptcyTracts.FirstOrDefault(y => y.Id.ToString() == x.TractId)?.DisplayOrderNumber ?? 0).ToString();
                    }
                });
                return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(splitTractList, notification.ToAlert());
            }

            return new Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>(new List<TractPropertyAccountListItemReactModel>(), notification.ToAlert());
        }

        protected override Tuple<IList<TractPropertyAccountListItemReactModel>, Alert> Handle(Request request)
        {
            return Split(request.Tract, request.ItemIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<TractPropertyAccountListItemReactModel>, Alert>>
        {
            public Request([NotNull] BankruptcyTract tract, [NotNull] ICollection<int> itemIds)
            {
                Tract = tract;
                ItemIds = itemIds;
            }

            public ICollection<int> ItemIds { get; }
            public BankruptcyTract Tract { get; }
        }
    }
}