using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class SplitBankruptcyTractAngular : RequestHandler<SplitBankruptcyTractAngular.Request, Tuple<SplitTractListAngularModel, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SplitBankruptcyTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<SplitTractListAngularModel, Notification> Split(BankruptcyTract bankruptcyTract, ICollection<int> itemIds)
        {
            if (bankruptcyTract.Inactive)
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("Bankruptcy Tract is inactive."));
            }

            if (!itemIds.Any())
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("No Property Accounts selected to split"));
            }

            if (bankruptcyTract.BankruptcyPropertyAccounts.Count == 1)
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("There is only one property account. There is no need to split it."));
            }

            var bankruptcyPropertyAccounts = bankruptcyTract.BankruptcyPropertyAccounts.Where(x => itemIds.Contains(x.Id)).ToList();

            var duplicates = bankruptcyTract.BankruptcyPropertyAccounts.Select(x => x.AccountNumber).GroupBy(x => x).Where(grp => grp.Count() > 1).ToList();
            if (duplicates.Any())
            {
                var selectedPropertyAccountNumbersOnTheTract = bankruptcyPropertyAccounts.Select(x => x.AccountNumber).ToList();
                foreach (var duplicate in duplicates)
                {
                    if (!selectedPropertyAccountNumbersOnTheTract.Contains(duplicate.Key))
                    {
                        continue;
                    }

                    if (selectedPropertyAccountNumbersOnTheTract.Count(x => x == duplicate.Key) != duplicate.Count())
                    {
                        return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("Cannot split Account Number {0} into separate tracts", duplicate.Key));
                    }
                }
            }

            if (bankruptcyPropertyAccounts.Count == bankruptcyTract.BankruptcyPropertyAccounts.Count)
            {
                bankruptcyPropertyAccounts.RemoveAt(0);
            }

            if (!bankruptcyPropertyAccounts.Any())
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("No Property Accounts to split"));
            }

            var bankruptcyCase = _mediator.TryGetBankruptcyCase(bankruptcyTract.BankruptcyCase.Id);
            var notification = Notification.Empty;
            var splitTractListModel = new SplitTractListAngularModel();
            foreach (var propertyAccountGroup in bankruptcyPropertyAccounts.GroupBy(x => x.AccountNumber).ToList())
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

                propertyAccountGroup.ForEach(x => splitTractListModel.Items.Add(new TractPropertyAccountListItemAngularModel
                {
                    Id = x.Id,
                    AccountNumber = x.AccountNumber,
                    GeoNumber = x.GeoNumber,
                    JurisdictionName = x.Jurisdiction.ContractSortName,
                    TractAccountNumber = splitTract.AccountNumber,
                    TractId = splitTract.Id
                }));
            }

            if (notification.IsValid)
            {
                bankruptcyTract.AccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleBankruptcyPropertyAccounts.Request(bankruptcyTract.BankruptcyPropertyAccounts)).Result;
                _mediator.SaveToSqlServer(bankruptcyTract);
                bankruptcyCase?.BankruptcyTracts.NormalizeDisplayOrderNumbers();
                bankruptcyTract.BankruptcyPropertyAccounts.ForEach(x => splitTractListModel.Items.Add(new TractPropertyAccountListItemAngularModel
                {
                    Id = x.Id,
                    AccountNumber = x.AccountNumber,
                    GeoNumber = x.GeoNumber,
                    JurisdictionName = x.Jurisdiction.ContractSortName,
                    TractAccountNumber = bankruptcyTract.AccountNumber,
                    TractNumber = bankruptcyTract.DisplayOrderNumber,
                    TractId = bankruptcyTract.Id
                }));

                splitTractListModel.Items.ForEach(x =>
                {
                    if (bankruptcyCase?.BankruptcyTracts.Any(y => y.Id == x.TractId) ?? false)
                    {
                        x.TractNumber = bankruptcyCase.BankruptcyTracts.FirstOrDefault(y => y.Id == x.TractId)?.DisplayOrderNumber ?? 0;
                    }
                });
                return new Tuple<SplitTractListAngularModel, Notification>(splitTractListModel, notification);
            }

            return new Tuple<SplitTractListAngularModel, Notification>(null, notification);
        }

        protected override Tuple<SplitTractListAngularModel, Notification> Handle(Request request)
        {
            return Split(request.Tract, request.ItemIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<SplitTractListAngularModel, Notification>>
        {
            public Request(BankruptcyTract tract, List<int> itemIds)
            {
                Tract = tract;
                ItemIds = itemIds;
            }

            public List<int> ItemIds { get; }
            public BankruptcyTract Tract { get; }
        }
    }
}