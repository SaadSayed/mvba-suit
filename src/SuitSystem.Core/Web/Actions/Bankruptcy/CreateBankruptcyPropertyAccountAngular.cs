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
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyPropertyAccountAngular : RequestHandler<CreateBankruptcyPropertyAccountAngular.Request, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyPropertyAccountAngularModel> Save(BankruptcyTract bankruptcyTract, IHaveCreateBankruptcyPropertyAccountFields request)
        {
            if (bankruptcyTract.HasBeenDismissed)
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>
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
                    return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(request.EnterprisePropertyAccountId));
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
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, populateAlert);
            }

            bankruptcyTract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);

            var propertyAccountsWithAccountNumber = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.BankruptcyTracts
                .Where(x => x != bankruptcyPropertyAccount.BankruptcyTract)
                .SelectMany(x => x.BankruptcyPropertyAccounts.Where(y => !y.Inactive))
                .Select(x => x)
                .Where(x => x.AccountNumber.Trim() == bankruptcyPropertyAccount.AccountNumber?.Trim())
                .ToList();

            if (propertyAccountsWithAccountNumber.Count > 0)
            {
                var tracts = propertyAccountsWithAccountNumber.Select(x => x.BankruptcyTract.AccountNumber).Distinct().ToList().CombineAsEnglishSentence();
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>
                {
                    Alert = Alert.Failure($"Cannot save Property Account with Account Number {bankruptcyPropertyAccount.AccountNumber} as it already exists in other Bankruptcy Tract(s) {tracts} in the case.")
                };
            }

            var alert = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            if (alert.IsSuccess())
            {
                if (!(enterprisePropertyAccount is null))
                {
                    _mediator.Send(new LinkAccountToBankruptcy.Request(bankruptcyTract.BankruptcyCase, enterprisePropertyAccount)).Wait();
                }

                _mediator.SaveToSqlServer(bankruptcyTract);
            }

            var bankruptcyTractAlert = alert.BuildAlert<TractPropertyAccount>(Operation.Save);
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(model, bankruptcyTractAlert);
        }

        protected override AngularResponseModel<BankruptcyPropertyAccountAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, alert);
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.TractId); // checked

            return Save(bankruptcyTract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyPropertyAccountAngularModel>>, IHaveCreateBankruptcyPropertyAccountFields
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