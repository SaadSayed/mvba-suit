using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ReactivateSuitCaseByIdAngular : RequestHandler<ReactivateSuitCaseByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateSuitCaseByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(Case @case)
        {
            @case.Inactive = false;
            var notification = _mediator.SaveToSqlServer(@case);
            return notification.ToAlert("Successfully reactivated the Case");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            return Reactivate(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
        }
    }
}