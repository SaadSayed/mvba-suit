using JetBrains.Annotations;

using MediatR;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyPropertyAccountAngularModel : RequestHandler<GetBankruptcyPropertyAccountAngularModel.Request, BankruptcyPropertyAccountAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyPropertyAccountAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyPropertyAccountAngularModel Get(BankruptcyPropertyAccount bankruptcyPropertyAccount, CalculationDate requestCalculationDate)
        {
            var calculationDate = requestCalculationDate ?? _mediator.CurrentTaxCalculationDate();

            return _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(calculationDate, bankruptcyPropertyAccount)).Result;
        }

        protected override BankruptcyPropertyAccountAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyPropertyAccountAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.BankruptcyPropertyAccountId); // checked

            return Get(bankruptcyPropertyAccount, request.CalculationDate);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountAngularModel>
        {
            public Request([NotNull] string bankruptcyPropertyAccountId, CalculationDate calculationDate = null)
            {
                BankruptcyPropertyAccountId = bankruptcyPropertyAccountId;
                CalculationDate = calculationDate;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string BankruptcyPropertyAccountId { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date), JsonIgnore]
            public CalculationDate CalculationDate { get; }
        }
    }
}