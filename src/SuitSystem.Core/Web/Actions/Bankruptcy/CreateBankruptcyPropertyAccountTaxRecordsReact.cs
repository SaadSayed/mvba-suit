using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyPropertyAccountTaxRecordsReact : RequestHandler<CreateBankruptcyPropertyAccountTaxRecordsReact.Request, ReactResponseModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyPropertyAccountTaxRecordsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPropertyAccountReactModel> Update(BankruptcyPropertyAccount bankruptcyPropertyAccount, [NotNull] IList<RequestAddTaxRecordModel> taxRecords)
        {
            if (bankruptcyPropertyAccount.BankruptcyTract.HasBeenDismissed)
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = Alert.Failure("Cannot change a Bankruptcy Property Account that has been deactivated.")
                };
            }

            var addTaxesResult = AddTaxes(bankruptcyPropertyAccount, taxRecords);
            if (!addTaxesResult.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = addTaxesResult
                };
            }

            var saveAlert = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            if (!saveAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, saveAlert);
            }

            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(model, addTaxesResult);
        }
        
        private Alert AddTaxes(BankruptcyPropertyAccount propertyAccount, [NotNull] IList<RequestAddTaxRecordModel> taxRecords)
        {
            if (!taxRecords.Any())
            {
                return Alert.Empty();
            }

            taxRecords = taxRecords.Where(x => x.BaseTax != "0").ToList();
            if (!taxRecords.Any())
            {
                return Alert.Failure("Base Taxes are all zero. No taxes added.");
            }

            var errorSubjurisdictions = new List<string>();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            foreach (var record in taxRecords)
            {
                var taxRecord = _mediator.Send(new ConvertToBankruptcyCaseTractTaxRecord.Request(record, propertyAccount, subjurisdictionCache)).Result;
                if (taxRecord.Id > 0)
                {
                    errorSubjurisdictions.Add(taxRecord.Subjurisdiction.ContractSortName);
                    continue;
                }
                var saveAlert = _mediator.SaveToSqlServer(taxRecord);
                if (saveAlert.IsSuccess())
                {
                    propertyAccount.BankruptcyTaxRecords.Add(taxRecord);
                }
                else
                {
                    errorSubjurisdictions.Add(taxRecord.Subjurisdiction.ContractSortName);
                }
            }

            var alert = errorSubjurisdictions.Count > 0
                ? Alert.Failure($"Some Subjurisdictions failed to save: {errorSubjurisdictions.CombineAsEnglishSentence()}.")
                : Alert.Success("Tax records successfully added.");
            return alert;
        }

        protected override ReactResponseModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, alert);
            }

            foreach (var item in request.TaxRecords)
            {
                if (!item.IsValidRequestComponent(out var componentAlert))
                {
                    return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(null, componentAlert);
                }
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.PropertyAccountId); // checked

            return Update(bankruptcyPropertyAccount, request.TaxRecords);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPropertyAccountReactModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("Tax Record")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<RequestAddTaxRecordModel> TaxRecords { get; set; } = new List<RequestAddTaxRecordModel>();
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";
        }
    }
}