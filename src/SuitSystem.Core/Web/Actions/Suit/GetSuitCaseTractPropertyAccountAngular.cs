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

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetSuitCaseTractPropertyAccountAngular : RequestHandler<GetSuitCaseTractPropertyAccountAngular.Request, BankruptcyPropertyAccountAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseTractPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyPropertyAccountAngularModel Edit(Request request, TractPropertyAccount tractPropertyAccount)
        {
            return _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(request.CalculationDate, tractPropertyAccount)).Result;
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

            var tractPropertyAccount = _mediator.GetTractPropertyAccount(request.TractPropertyAccountId); // checked

            return Edit(request, tractPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountAngularModel>
        {
            public Request(string tractPropertyAccountId, CalculationDate calculationDate)
            {
                TractPropertyAccountId = tractPropertyAccountId;
                CalculationDate = calculationDate;
            }

            [TsNotNull, NotNull, ValidationType(typeof(TractPropertyAccount))]
            public string TractPropertyAccountId { get; }
            [TsNotNull, NotNull, JsonIgnore]
            public CalculationDate CalculationDate { get; }
        }
    }
}