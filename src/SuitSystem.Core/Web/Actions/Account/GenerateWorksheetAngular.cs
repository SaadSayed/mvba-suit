using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateWorksheetAngular : RequestHandler<GenerateWorksheetAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateWorksheetAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(EnterprisePropertyAccount enterprisePropertyAccount, int? taxCalculationMonth, int? taxCalculationYear)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var calculationMonth = taxCalculationMonth ?? currentDateTime.Month;
            var calculationYear = taxCalculationYear ?? currentDateTime.Year;
            var calculationDate = new CalculationDate(calculationMonth, calculationYear);

            var alert = _mediator.Send(new GenerateWorksheetDocument.Request(enterprisePropertyAccount, calculationDate)).Result;
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            int? taxCalculationYear = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationYear))
            {
                taxCalculationYear = request.TaxCalculationYear.GetYear();  // checked by IsValidRequest
            }

            int? taxCalculationMonth = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationMonth))
            {
                taxCalculationMonth = request.TaxCalculationMonth.GetMonth();  // checked by IsValidRequest
            }
            return Generate(enterprisePropertyAccount, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
        }
    }
}