using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Service
{
    [UsedImplicitly]
    public sealed class DismissTract : RequestHandler<DismissTract.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DismissTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Dismiss(Tract tract)
        {
            var verifyCanDismiss = _mediator.Send(new GetCanDismissTract.Request(tract)).Result;
            if (!verifyCanDismiss.IsSuccess())
            {
                return verifyCanDismiss;
            }

            if (tract.Inactive)
            {
                return Alert.Failure($"{DomainEntityUIDescription.GetFor(typeof(Tract))} has already been dismissed/released");
            }

            tract.Inactive = true;
            return _mediator.SaveToSqlServer(tract);
        }

        protected override Alert Handle(Request request)
        {
            return Dismiss(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}