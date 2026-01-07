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
    public sealed class CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact : RequestHandler<CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request, ReactResponseListModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<BankruptcyPropertyAccountReactModel> Create(BankruptcyTract bankruptcyTract, IList<EnterprisePropertyAccount> enterprisePropertyAccounts)
        {
            var accountNumberJurisdictionLookup = bankruptcyTract.BankruptcyCase
                .BankruptcyTracts.SelectMany(x=>x.BankruptcyPropertyAccounts.Where(y=>!y.Inactive))
                .Select(x => x.AccountNumber + "|" + x.Jurisdiction.Key)
                .ToHashSet();

            var bankruptcyPropertyAccounts = _mediator.Send(new ConvertToBankruptcyPropertyAccountList.Request(enterprisePropertyAccounts)).Result;
            foreach (var bankruptcyPropertyAccount in bankruptcyPropertyAccounts)
            {
                var key = bankruptcyPropertyAccount.AccountNumber + "|" + bankruptcyPropertyAccount.Jurisdiction.Key;
                if (accountNumberJurisdictionLookup.Contains(key))
                {
                    return new ReactResponseListModel<BankruptcyPropertyAccountReactModel>(null, Alert.Failure("Cannot add duplicate Property Accounts to the same bankruptcy case (" + bankruptcyPropertyAccount.AccountNumber+" in "+bankruptcyPropertyAccount.Jurisdiction.Key + ")."));
                }
            }

            var saveNotification = new Notification();
            foreach (var bankruptcyPropertyAccount in bankruptcyPropertyAccounts)
            {
                bankruptcyTract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
                var alert = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);

                saveNotification.Add(alert.ToNotification());
            }
            

            if (!saveNotification.IsValid)
            {
                return new ReactResponseListModel<BankruptcyPropertyAccountReactModel>(null, saveNotification.BuildAlert<BankruptcyTract>(Operation.Save));
            }
            _mediator.Send(new GenerateBankruptcyAddedLastAction.Request(bankruptcyTract)).Wait();


            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var items = bankruptcyPropertyAccounts
                .Select(x => _mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, x)).Result)
                .ToList();

            return new ReactResponseListModel<BankruptcyPropertyAccountReactModel>(items, Alert.Success(bankruptcyPropertyAccounts.Count == 1 ? "Bankruptcy Property Account was successfully saved." : "Bankruptcy Property Accounts were successfully saved."));
        }

        protected override ReactResponseListModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<BankruptcyPropertyAccountReactModel>(null, alert);
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.BankruptcyTractId); // checked
            var enterprisePropertyAccounts = request.EnterprisePropertyAccountIds
                .Select(x => _mediator.TryGetEnterprisePropertyAccount(x))
                .Where(x => null != x)
                .ToList();

            if (!enterprisePropertyAccounts.Any())
            {
                return new ReactResponseListModel<BankruptcyPropertyAccountReactModel>(null, Alert.Failure("Select at least one account."));
            }
            return Create(bankruptcyTract, enterprisePropertyAccounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<BankruptcyPropertyAccountReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string BankruptcyTractId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        }
    }
}