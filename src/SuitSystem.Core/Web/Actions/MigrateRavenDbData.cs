using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Infrastructure.Messaging;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class MigrateRavenDbData : RequestHandler<MigrateRavenDbData.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MigrateRavenDbData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Migrate()
        {
            _mediator.Send(new RunDataUpdaters.Request()).Wait();
            return Alert.Success("Successfully migrated the RavenDB data.");
        }

        protected override Alert Handle(Request request)
        {
            return Migrate();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}