using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeactivateDefendantAngular : RequestHandler<DeactivateDefendantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateDefendantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Deactivate(Defendant defendant)
        {
            return _mediator.Send(new DismissMultipleSuitCaseDefendants.Request(defendant)).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var defendant = _mediator.GetDefendant(request.Id); // checked

            return Deactivate(defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Defendant))]
            public string Id { get; set; } = "";
        }
    }
}