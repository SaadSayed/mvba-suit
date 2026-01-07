using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyTractsFromEnterprisePropertyAccountsReact : RequestHandler<CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request, ReactResponseListModel<BankruptcyTractReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyTractsFromEnterprisePropertyAccountsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyTractReactModel> Create(BankruptcyCase bankruptcyCase, IList<EnterprisePropertyAccount> enterprisePropertyAccounts)
        {
            var accountNumberJurisdictionLookup = bankruptcyCase
                .BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts.Where(y => !y.Inactive))
                .Select(x => x.AccountNumber + "|" + x.Jurisdiction.Key)
                .ToHashSet();

            var newTracts = _mediator.Send(new ConvertToBankruptcyCaseTractList.Request(enterprisePropertyAccounts)).Result;
            foreach (var tract in newTracts)
            {
                var keys = tract.BankruptcyPropertyAccounts.Where(y => !y.Inactive)
                    .Select(x => x.AccountNumber + "|" + x.Jurisdiction.Key)
                    .ToList();
                var duplicates = keys.Where(x => accountNumberJurisdictionLookup.Contains(x)).ToList();
                if (duplicates.Any())
                {
                    return new ReactResponseListModel<BankruptcyTractReactModel>(null, Alert.Failure("Cannot add duplicate Property Accounts to the same case (" + duplicates.Select(x => x.Split('|')[0]).Join(", ") + ")."));
                }
            }

            var saveNotification = new Notification();
            foreach (var tract in newTracts)
            {
                bankruptcyCase.BankruptcyTracts.Add(tract);
                var alert = _mediator.SaveToSqlServer(tract);

                if (alert.IsSuccess())
                {
                    _mediator.Send(new GenerateBankruptcyAddedLastAction.Request(tract)).Wait();
                }

                saveNotification.Add(alert.ToNotification());
            }

            if (!saveNotification.IsValid)
            {
                return new ReactResponseListModel<BankruptcyTractReactModel>(null, saveNotification.BuildAlert<BankruptcyTract>(Operation.Save));
            }

            var items = bankruptcyCase.BankruptcyTracts
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => _mediator.Send(new ConvertToBankruptcyTractReactModel.Request(x)).Result)
                .ToList();

            return new ReactResponseListModel<BankruptcyTractReactModel>(items, Alert.Success(newTracts.Count == 1 ? "Bankruptcy Tract was successfully saved." : "Bankruptcy Tracts were successfully saved."));
        }

        protected override ReactResponseListModel<BankruptcyTractReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyTractReactModel>(null, alert);
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            var enterprisePropertyAccounts = request.EnterprisePropertyAccountIds
                .Select(x => _mediator.TryGetEnterprisePropertyAccount(x))
                .Where(x => null != x)
                .ToList();

            if (!enterprisePropertyAccounts.Any())
            {
                return new ReactResponseListModel<BankruptcyTractReactModel>(null, Alert.Failure("Select at least one property account."));
            }
            return Create(bankruptcyCase, enterprisePropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyTractReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        }
    }
}