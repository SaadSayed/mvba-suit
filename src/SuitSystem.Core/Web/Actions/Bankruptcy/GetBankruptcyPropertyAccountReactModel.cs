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
    public sealed class GetBankruptcyPropertyAccountReactModel : RequestHandler<GetBankruptcyPropertyAccountReactModel.Request, ReactResponseModel<BankruptcyPropertyAccountReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyPropertyAccountReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyPropertyAccountReactModel> Get(BankruptcyPropertyAccount bankruptcyPropertyAccount, CalculationDate calculationDate)
        {
            var model = _mediator.Send(new ConvertToBankruptcyPropertyAccountReactModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
            return new ReactResponseModel<BankruptcyPropertyAccountReactModel>(model, Alert.Empty());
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

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.BankruptcyPropertyAccountId); // checked
            var calculationDate = new CalculationDate(
                request.TaxCalculationMonth.GetMonth(), // checked
                request.TaxCalculationYear.GetYear()); // checked

            return Get(bankruptcyPropertyAccount, calculationDate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyPropertyAccountReactModel>>
        {
            public Request([NotNull] string bankruptcyPropertyAccountId, [NotNull] CalculationDate calculationDate)
            {
                BankruptcyPropertyAccountId = bankruptcyPropertyAccountId;
                TaxCalculationMonth = calculationDate.Month.ToString();
                TaxCalculationYear = calculationDate.Year.ToString();
            }

            public Request([NotNull] string bankruptcyPropertyAccountId, [NotNull] RequestCalculationDate calculationDate)
            {
                BankruptcyPropertyAccountId = bankruptcyPropertyAccountId;
                TaxCalculationMonth = calculationDate.Month;
                TaxCalculationYear = calculationDate.Year;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string BankruptcyPropertyAccountId { get; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Month)]
            public string TaxCalculationMonth { get; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; }
        }
    }
}