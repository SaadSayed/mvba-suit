using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RepopulateEfileTexasCodes : RequestHandler<RepopulateEfileTexasCodes.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RepopulateEfileTexasCodes(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate()
        {
            _mediator.Send(new PopulateEFileTexasCodeCache.Request()).Wait();
            return Alert.Success("Successfully repopulated the eFileTexas code cache.");
        }

        protected override Alert Handle(Request request)
        {
            return Populate();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}