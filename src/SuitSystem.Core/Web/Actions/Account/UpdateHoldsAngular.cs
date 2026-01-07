using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class UpdateHoldsAngular : RequestHandler<UpdateHoldsAngular.Request, ImportAccountsModel>
    {
        private const string ImportedHoldSourceString = "import holds";

        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateHoldsAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private ImportAccountsModel Import(Request request, [NotNull] Jurisdiction jurisdiction, [CanBeNull] Hold hold)
        {
            var result = new ImportAccountsModel();
            var selectedEnterprisePropertyAccountIds = request.SelectedAccounts;
            var hasAccountNumbers = !(selectedEnterprisePropertyAccountIds is null || selectedEnterprisePropertyAccountIds.Count == 0);
            var hasHoldType = !(hold is null);
            if (!hasAccountNumbers || !hasHoldType)
            {
                var matchingAccounts = _mediator.Send(new GetImportAccountsMatchingAccounts.Request(jurisdiction, request.AccountNumbers, request.GeoNumbers, hold)).Result;
                if (!(matchingAccounts.Alert is null))
                {
                    result.Alert = matchingAccounts.Alert;
                    return result;
                }

                if (!hasAccountNumbers && !hasHoldType)
                {
                    return result;
                }

                if (!hasHoldType)
                {
                    matchingAccounts.Alert = Alert.Failure("Please select a Hold type.");
                    return result;
                }

                matchingAccounts.Alert = Alert.Failure("Select the accounts that you want to update.");
                return matchingAccounts;
            }

            var selectedAction = request.SelectedAction ?? "add";

            switch (selectedAction)
            {
                case "add":
                    result.Alert = AddHolds(hold, selectedEnterprisePropertyAccountIds);
                    break;
                case "remove":
                    result.Alert = RemoveHolds(hold, selectedEnterprisePropertyAccountIds);
                    break;
                case "remove_imported":
                    result.Alert = RemoveHolds(hold, selectedEnterprisePropertyAccountIds, true);
                    break;
            }

            var accountsAfterUpdate = _mediator.Send(new GetImportAccountsMatchingAccounts.Request(jurisdiction, request.AccountNumbers, request.GeoNumbers, hold)).Result;

            result.Action = accountsAfterUpdate.Action;
            result.AccountInfo = accountsAfterUpdate.AccountInfo;
            result.SelectedAccounts = new List<string>();

            return result;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private Alert AddHolds(Hold hold, IList<string> enterprisePropertyAccountIds)
        {
            // ReSharper disable once PossibleNullReferenceException
            var historyDescription = hold.Name + " added via import";
            var currentUser = _mediator.CurrentUser();
            var currentDateTime = _mediator.CurrentDateTime();
            var accounts = _mediator.Send(new GetEnterprisePropertyAccountsInOrder.Request(enterprisePropertyAccountIds)).Result.ToList();

            var changedAccounts = new List<EnterprisePropertyAccount>();

            foreach (var account in accounts
                         .Where(account => account.Holds.All(x => x.HoldKey != hold.Key)))
            {
                if (account.Holds.Any(x => x.HoldKey == hold.Key))
                {
                    continue;
                }

                account.Holds.Add(new PropertyAccountHold
                {
                    AlteringUser = currentUser.LoginName,
                    Date = currentDateTime.ConvertLocalToUTCDateTime(),
                    HoldKey = hold.Key,
                    Source = ImportedHoldSourceString
                });

                account.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    User = currentUser.LoginName,
                    Description = historyDescription,
                    TypeCode = PropertyAccountHistoryType.HoldHistory.Description
                });
                changedAccounts.Add(account);
            }

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var item in changedAccounts)
                {
                    session.Store(item);
                }

                session.SaveChanges("add holds");
            }

            return Alert.Success("Accounts updated.");
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private Alert RemoveHolds(Hold hold, IList<string> enterprisePropertyAccountIds, bool importedOnly = false)
        {
            // ReSharper disable once PossibleNullReferenceException
            var historyDescription = hold.Name + " removed via import";
            var currentUser = _mediator.CurrentUser();
            var currentDateTime = _mediator.CurrentDateTime();
            var accounts = _mediator.Send(new GetEnterprisePropertyAccountsInOrder.Request(enterprisePropertyAccountIds)).Result.ToList();

            var changedAccounts = new List<EnterprisePropertyAccount>();

            foreach (var account in accounts
                         .Where(account => account.Holds.Any(x => x.HoldKey == hold.Key)))
            {
                // ReSharper disable once PossibleNullReferenceException
                var numHoldsBefore = account.Holds.Count;
                account.Holds.RemoveAll(x => importedOnly ? x.Source == ImportedHoldSourceString && x.HoldKey == hold.Key : x.HoldKey == hold.Key);

                if (account.Holds.Count == numHoldsBefore)
                {
                    continue;
                }

                account.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    User = currentUser.LoginName,
                    Description = historyDescription,
                    TypeCode = PropertyAccountHistoryType.HoldHistory.Description
                });
                changedAccounts.Add(account);
            }

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var item in changedAccounts)
                {
                    session.Store(item);
                }

                session.SaveChanges("remove holds");
            }

            return Alert.Success("Accounts updated.");
        }

        protected override ImportAccountsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ImportAccountsModel
                {
                    Alert = alert
                };
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Jurisdiction.SelectedValue?.Key); // checked

            var holdKey = request.HoldType?.SelectedValue?.Key;
            Hold hold = null;
            if (!string.IsNullOrEmpty(holdKey))
            {
                hold = _mediator.GetHold(holdKey); // checked
            }
            return Import(request, jurisdiction, hold);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ImportAccountsModel>, IHaveImportAccountsSearchFields
        {
            public IList<string> SelectedAccounts { get; set; } = new List<string>();
            public string SelectedAction { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey HoldType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string AccountNumbers { get; set; }
            [TsNull]
            public string GeoNumbers { get; set; }
        }
    }
}