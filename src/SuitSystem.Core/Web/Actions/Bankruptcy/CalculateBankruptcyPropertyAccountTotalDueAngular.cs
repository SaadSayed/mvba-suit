using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CalculateBankruptcyPropertyAccountTotalDueAngular : RequestHandler<CalculateBankruptcyPropertyAccountTotalDueAngular.Request, PropertyAccountTotalDueAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateBankruptcyPropertyAccountTotalDueAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountTotalDueAngularModel CalculateTotalDue(BankruptcyTaxRecord bankruptcyTaxRecord, int taxCalculationMonth, int taxCalculationYear, decimal baseTax)
        {
            var calculationDate = new CalculationDate(taxCalculationMonth, taxCalculationYear);

            var taxRecordModels = _mediator.Send(new CalculateTaxRecordTotalDueForAngular.Request(calculationDate, baseTax, bankruptcyTaxRecord)).Result;
            return new PropertyAccountTotalDueAngularModel
            {
                TaxRecord = taxRecordModels.FirstOrDefault(x => x.Id == bankruptcyTaxRecord.Id),
                SubTotal = taxRecordModels.FirstOrDefault(x => x.IsSubTotal),
                Total = taxRecordModels.FirstOrDefault(x => x.IsTotal),
                Alert = Alert.Success("")
            };
        }

        protected override PropertyAccountTotalDueAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PropertyAccountTotalDueAngularModel
                {
                    Alert = alert
                };
            }

            var bankruptcyTaxRecord = _mediator.GetBankruptcyTaxRecord(request.TaxRecordId); // checked
            var taxCalculationYear = request.TaxCalculationYear.GetYear(); // checked
            var taxCalculationMonth = request.TaxCalculationMonth.GetMonth(); // checked
            var baseTax = request.BaseTax.GetDecimal(); // checked

            return CalculateTotalDue(bankruptcyTaxRecord, taxCalculationMonth, taxCalculationYear, baseTax);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountTotalDueAngularModel>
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