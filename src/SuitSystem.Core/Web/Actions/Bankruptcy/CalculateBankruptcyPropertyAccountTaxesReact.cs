using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CalculateBankruptcyPropertyAccountTaxesReact : RequestHandler<CalculateBankruptcyPropertyAccountTaxesReact.Request, ReactResponseModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CalculateBankruptcyPropertyAccountTaxesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPropertyAccountReactModel> CalculateTaxes([NotNull] string requestPropertyAccountId, int taxCalculationMonth, int taxCalculationYear)
        {
            var calculationDate = new RequestCalculationDate(taxCalculationMonth, taxCalculationYear);

            var propertyAccountModel = _mediator.Send(new GetBankruptcyPropertyAccountReactModel.Request(requestPropertyAccountId, calculationDate)).Result;
            propertyAccountModel.Alert = Alert.Success($"Taxes were updated for {calculationDate}");
            return propertyAccountModel;
        }

        protected override ReactResponseModel<BankruptcyPropertyAccountReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyPropertyAccountReactModel>
                {
                    Alert = alert
                };
            }

            var taxCalculationYear = request.TaxCalculationYear.GetYear(); // checked
            var taxCalculationMonth = request.TaxCalculationMonth.GetMonth(); // checked

            return CalculateTaxes(request.PropertyAccountId, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPropertyAccountReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Month)]
            public string TaxCalculationMonth { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";
        }
    }
}