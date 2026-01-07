using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class SplitTract : RequestHandler<SplitTract.Request, Tuple<SplitTractListAngularModel, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SplitTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<SplitTractListAngularModel, Notification> Split(Tract tract, ICollection<int> requestItemIds)
        {
            if (tract.Inactive)
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("Tract is inactive."));
            }

            if (tract.SaleTracts.Any())
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("Cannot Split as the Tract is on a Sale."));
            }

            if (!requestItemIds.Any())
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("No Property Accounts selected to split"));
            }

            if (tract.TractPropertyAccounts.Count == 1)
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("There is only one property account. There is no need to split it."));
            }

            var tractPropertyAccounts = tract.TractPropertyAccounts.Where(x => requestItemIds.Contains(x.Id)).ToList();

            var duplicates = tract.TractPropertyAccounts.Select(x => x.AccountNumber).GroupBy(x => x).Where(grp => grp.Count() > 1).ToList();
            if (duplicates.Any())
            {
                var selectedPropertyAccountNumbersOnTheTract = tractPropertyAccounts.Select(x => x.AccountNumber).ToList();
                foreach (var duplicate in duplicates)
                {
                    if (selectedPropertyAccountNumbersOnTheTract.Contains(duplicate.Key))
                    {
                        if (selectedPropertyAccountNumbersOnTheTract.Count(x => x == duplicate.Key) != duplicate.Count())
                        {
                            return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("Cannot split Account Number {0} into separate tracts", duplicate.Key));
                        }
                    }
                }
            }

            if (tractPropertyAccounts.Count == tract.TractPropertyAccounts.Count)
            {
                tractPropertyAccounts.RemoveAt(0);
            }

            if (!tractPropertyAccounts.Any())
            {
                return new Tuple<SplitTractListAngularModel, Notification>(null, Notification.ErrorFor("No Property Accounts to split"));
            }

            var @case = tract.Case;
            var saveAlert = Alert.Empty();
            var splitTractListModel = new SplitTractListAngularModel();
            foreach (var tractPropertyAccountGroup in tractPropertyAccounts.GroupBy(x => x.AccountNumber).ToList())
            {
                tractPropertyAccountGroup.ForEach(x => tract.TractPropertyAccounts.Remove(x));
                var splitTract = _mediator.Send(new ConvertToSuitCaseTract.Request(tractPropertyAccountGroup.ToList())).Result;
                splitTract.DeedReference = tract.DeedReference;
                splitTract.LegalDescription = tract.LegalDescription;
                splitTract.MarketValue = tract.MarketValue;
                splitTract.SitusAddress = tract.SitusAddress;
                splitTract.AccountType = tract.AccountType;
                splitTract.MobileHomeLienType = tract.MobileHomeLienType;
                splitTract.MobileHomeNumber = tract.MobileHomeNumber;
                tract.Defendants.ForEach(x => splitTract.Defendants.Add(x));
                tract.TractCoPlaintiffs.ForEach(x => splitTract.TractCoPlaintiffs.Add(x));
                tract.NonMvbaClients.ForEach(x => splitTract.NonMvbaClients.Add(x));
                @case.Tracts.Add(splitTract);
                splitTract.DisplayOrderNumber = tract.DisplayOrderNumber;
                saveAlert = _mediator.SaveToSqlServer(splitTract);
                if (!saveAlert.IsSuccess())
                {
                    break;
                }

                tractPropertyAccountGroup.ForEach(x => splitTractListModel.Items.Add(new TractPropertyAccountListItemAngularModel
                {
                    Id = x.Id,
                    AccountNumber = x.AccountNumber,
                    GeoNumber = x.GeoNumber,
                    JurisdictionName = x.Jurisdiction.ContractSortName,
                    TractAccountNumber = splitTract.AccountNumber,
                    TractId = splitTract.Id
                }));
            }

            if (saveAlert.IsSuccess())
            {
                tract.AccountNumber = _mediator.Send(new GetDisplayAccountNumberForMultipleTractPropertyAccounts.Request(tract.TractPropertyAccounts)).Result;
                _mediator.SaveToSqlServer(tract);
                @case.Tracts.NormalizeDisplayOrderNumbers();
                tract.TractPropertyAccounts.ForEach(x => splitTractListModel.Items.Add(new TractPropertyAccountListItemAngularModel
                {
                    Id = x.Id,
                    AccountNumber = x.AccountNumber,
                    GeoNumber = x.GeoNumber,
                    JurisdictionName = x.Jurisdiction.ContractSortName,
                    TractAccountNumber = tract.AccountNumber,
                    TractNumber = tract.DisplayOrderNumber,
                    TractId = tract.Id
                }));

                splitTractListModel.Items.ForEach(x =>
                {
                    if (!(@case is null) && @case.Tracts.Any(y => y.Id == x.TractId))
                    {
                        x.TractNumber = @case.Tracts.FirstOrDefault(y => y.Id == x.TractId)?.DisplayOrderNumber ?? 0;
                    }
                });
                return new Tuple<SplitTractListAngularModel, Notification>(splitTractListModel, saveAlert.ToNotification());
            }

            return new Tuple<SplitTractListAngularModel, Notification>(null, saveAlert.ToNotification());
        }

        protected override Tuple<SplitTractListAngularModel, Notification> Handle(Request request)
        {
            return Split(request.Tract, request.ItemIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<SplitTractListAngularModel, Notification>>
        {
            public Request(Tract tract, ICollection<int> itemIds)
            {
                Tract = tract;
                ItemIds = itemIds;
            }

            public Tract Tract { get; }
            public ICollection<int> ItemIds { get; }
        }
    }
}