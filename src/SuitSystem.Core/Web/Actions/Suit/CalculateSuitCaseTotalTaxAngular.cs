using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CalculateSuitCaseTotalTaxAngular : RequestHandler<CalculateSuitCaseTotalTaxAngular.Request, TaxCalculationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateSuitCaseTotalTaxAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TaxCalculationModel CalculateTotalTaxForCase(Case @case, int taxCalculationMonth, int taxCalculationYear)
        {
            var result = new TaxCalculationModel
            {
                TaxCalculationMonth = taxCalculationMonth,
                TaxCalculationYear = taxCalculationYear,
                Id = @case.Id,
                TotalTax = ""
            };

            if (@case.ActiveTracts.Any())
            {
                var includeSuitFees = @case.FileDate.HasValue;
                var calculationDate = new CalculationDate(taxCalculationMonth, taxCalculationYear);
                _mediator.Send(new UpdateSuitCaseTaxes.Request(@case, includeSuitFees, calculationDate)).Wait();
                result.TotalTax = @case.ActiveTracts.SelectMany(x => x.TractPropertyAccounts).Sum(x => x.CurrentTotalDue).FormatAsDollarValue();
            }

            return result;
        }

        protected override TaxCalculationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new TaxCalculationModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked
            var taxCalculationYear = request.TaxCalculationYear.GetYear(); // checked
            var taxCalculationMonth = request.TaxCalculationMonth.GetMonth(); // checked

            return CalculateTotalTaxForCase(@case, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TaxCalculationModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Month)]
            public string TaxCalculationMonth { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
        }
    }
}