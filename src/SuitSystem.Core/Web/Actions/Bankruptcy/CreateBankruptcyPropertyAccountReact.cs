using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyPropertyAccountReact : RequestHandler<CreateBankruptcyPropertyAccountReact.Request, ReactResponseModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyPropertyAccountReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPropertyAccountReactModel> Save(BankruptcyTract bankruptcyTract, IHaveCreateBankruptcyPropertyAccountFields request)
        {
            if (bankruptcyTract.HasBeenDismissed)
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure("Cannot save a Bankruptcy Property Account to a Tract that has been dismissed.")
                };
            }

            BankruptcyPropertyAccount bankruptcyPropertyAccount;

            EnterprisePropertyAccount enterprisePropertyAccount = null;
            if (!string.IsNullOrEmpty(request.EnterprisePropertyAccountId))
            {
                enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
                if (enterprisePropertyAccount is null)
                {
                    return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(request.EnterprisePropertyAccountId ?? ""));
                }
                bankruptcyPropertyAccount = _mediator.Send(new ConvertToBankruptcyPropertyAccount.Request(enterprisePropertyAccount)).Result;
            }
            else
            {
                bankruptcyPropertyAccount = new BankruptcyPropertyAccount();
            }

            bankruptcyPropertyAccount.BankruptcyTract = bankruptcyTract;

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseTractPropertyAccount.Request(request, bankruptcyPropertyAccount)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, populateAlert);
            }
            
            var bankruptcyPropertyAccounts = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.BankruptcyTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => x.Id != bankruptcyPropertyAccount.Id)
                .ToList();

            var accountsWithSameAccountNumber = bankruptcyPropertyAccounts
                .Where(x => x.AccountNumber.Trim() == bankruptcyPropertyAccount.AccountNumber?.Trim())
                .ToList();

            var accountsWithSameAccountNumberButDifferentJurisdiction = accountsWithSameAccountNumber
                .Where(x => x.Jurisdiction != bankruptcyPropertyAccount.Jurisdiction)
                .ToList();

            if (accountsWithSameAccountNumberButDifferentJurisdiction.Count > 0)
            {
                var tracts = accountsWithSameAccountNumberButDifferentJurisdiction
                    .Select(x => x.BankruptcyTract)
                    .Where(x=>x.Id != bankruptcyPropertyAccount.BankruptcyTract.Id)
                    .Distinct()
                    .ToList();
                if (tracts.Count > 0)
                {
                    var tractLabel = tracts.Select(x => x.AccountNumber).First();
                    return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, Alert.Failure($"Cannot save Property Account with Account Number {bankruptcyPropertyAccount.AccountNumber} as it already exists in other Bankruptcy Tract {tractLabel} with different Jurisdiction."));
                }
            }

            var accountsWithSameJurisdictionAndAccountNumber = accountsWithSameAccountNumber
                .Where(x => x.Jurisdiction == bankruptcyPropertyAccount.Jurisdiction)
                .ToList();

            if (accountsWithSameJurisdictionAndAccountNumber.Count > 0)
            {
                var tracts = accountsWithSameJurisdictionAndAccountNumber.Select(x => x.BankruptcyTract.AccountNumber).Distinct().ToList().CombineAsEnglishSentence();
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure($"Cannot save Property Account with Account Number {bankruptcyPropertyAccount.AccountNumber} as it already exists in other Bankruptcy Tract(s) {tracts} in the case.")
                };
            }
            
            bankruptcyPropertyAccount.BankruptcyTract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);

            var alert = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            if (alert.IsSuccess())
            {
                if (!(enterprisePropertyAccount is null))
                {
                    _mediator.Send(new LinkAccountToBankruptcy.Request(bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase, enterprisePropertyAccount)).Wait();
                }

                foreach (var bankruptcyTaxRecord in bankruptcyPropertyAccount.BankruptcyTaxRecords)
                {
                    _mediator.SaveToSqlServer(bankruptcyTaxRecord);
                }
            }

            var bankruptcyTractAlert = alert.BuildAlert<TractPropertyAccount>(Operation.Save);
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(model, bankruptcyTractAlert);
        }

        protected override ReactResponseModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, alert);
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.TractId); // checked

            return Save(bankruptcyTract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPropertyAccountReactModel>>, IHaveCreateBankruptcyPropertyAccountFields
        {
            [TsNull]
            public string EnterprisePropertyAccountId { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract)), ValidationIsPrimaryKeyForThisRequest]
            public string TractId { get; set; } = "";
            [TsNotNull]
            public string JurisdictionKey { get; set; } = "";
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNull]
            public string GeoNumber { get; set; }
            [TsNull]
            public string PropertyTypeKey { get; set; }
        }
    }
}