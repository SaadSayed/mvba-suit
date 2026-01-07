using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyPropertyAccountReact : RequestHandler<UpdateBankruptcyPropertyAccountReact.Request, ReactResponseModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyPropertyAccountReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPropertyAccountReactModel> Update(BankruptcyPropertyAccount bankruptcyPropertyAccount, IHavePopulateBankruptcyPropertyAccountFields request)
        {
            if (bankruptcyPropertyAccount.BankruptcyTract.HasBeenDismissed)
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure("Cannot change a Bankruptcy Property Account that has been deactivated.")
                };
            }

            if (bankruptcyPropertyAccount.AccountNumber != request.AccountNumber)
            {
                // make sure that account number doesn't already exist on any other tract
                var tracts = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.BankruptcyTracts;
                var otherTracts = tracts.Where(x => x.Id != bankruptcyPropertyAccount.BankruptcyTract.Id).ToList();
                var otherPropertyAccounts = otherTracts.SelectMany(x => x.BankruptcyPropertyAccounts).ToList();
                var otherPropertyAccountsWithRequestedAccountNumber = otherPropertyAccounts.Where(x => x.AccountNumber == request.AccountNumber).ToList();
                if (otherPropertyAccountsWithRequestedAccountNumber.Count > 0)
                {
                    var tractList = otherPropertyAccountsWithRequestedAccountNumber.Select(x => x.BankruptcyTract).Distinct().ToList();
                    var tractInfo = tractList.Select(x => x.AccountNumber).ToList().CombineAsEnglishSentence();
                    var sOrEmpty = tractList.Count > 1 ? "s" : "";
                    return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                    {
                        Alert = Alert.Failure($"Account Number {request.AccountNumber} already exists on Tract{sOrEmpty} {tractInfo}.")
                    };
                }
            }

            var populateAlert = _mediator.Send(new PopulateBankruptcyCaseTractPropertyAccount.Request(request, bankruptcyPropertyAccount)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);

            var alert = notification.BuildAlert<TractPropertyAccount>(Operation.Save);
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(model, alert);
        }

        protected override ReactResponseModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, alert);
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.Id); // checked

            return Update(bankruptcyPropertyAccount, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPropertyAccountReactModel>>, IHaveUpdateBankruptcyPropertyAccountFieldsReact
        {
            [TsNotNull]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string JurisdictionKey { get; set; } = "";
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNull]
            public string GeoNumber { get; set; }
            [TsNull, ValidationType(typeof(PropertyAccountType))]
            public string PropertyTypeKey { get; set; }
        }
    }
}