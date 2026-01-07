using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class QueueUpdateRavenDbTaxes : RequestHandler<QueueUpdateRavenDbTaxes.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public QueueUpdateRavenDbTaxes(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _mediator = mediator;
        }

        private Alert Update()
        {
            var message = new Core.Service.UpdateRavenDbTaxes.UpdateRavenDbTaxesAsync.Request(false);
            _ravenDbMessageRepository.Save(message, _mediator.CurrentUser().LoginName);
            return Alert.Success("Request queued.");
        }

        protected override Alert Handle(Request request)
        {
            return Update();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}