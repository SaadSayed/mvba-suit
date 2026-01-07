using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CalculateBankruptcyPropertyAccountTotalDueReact : RequestHandler<CalculateBankruptcyPropertyAccountTotalDueReact.Request, ReactResponseModel<PropertyAccountTotalDueReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateBankruptcyPropertyAccountTotalDueReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountTotalDueReactModel CalculateTotalDue(BankruptcyTaxRecord bankruptcyTaxRecord, int taxCalculationMonth, int taxCalculationYear, decimal baseTax)
        {
            var calculationDate = new CalculationDate(taxCalculationMonth, taxCalculationYear);

            var taxRecordModel = _mediator.Send(new CalculateBankruptcyTaxRecordTotalDueForReact.Request(calculationDate, baseTax, bankruptcyTaxRecord)).Result;
            return new PropertyAccountTotalDueReactModel
            {
                TotalDue = taxRecordModel.TotalDue
            };
        }

        protected override ReactResponseModel<PropertyAccountTotalDueReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<PropertyAccountTotalDueReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyTaxRecord = _mediator.GetBankruptcyTaxRecord(request.TaxRecordId); // checked
            var taxCalculationYear = request.TaxCalculationYear.GetYear(); // checked
            var taxCalculationMonth = request.TaxCalculationMonth.GetMonth(); // checked
            var baseTax = request.BaseTax.GetDecimal(); // checked

            var model = CalculateTotalDue(bankruptcyTaxRecord, taxCalculationMonth, taxCalculationYear, baseTax);
            return new ReactResponseModel<PropertyAccountTotalDueReactModel>(model, Alert.Empty());
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<PropertyAccountTotalDueReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTaxRecord))]
            public string TaxRecordId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
            public string BaseTax { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Month)]
            public string TaxCalculationMonth { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; } = "";
        }
    }
}