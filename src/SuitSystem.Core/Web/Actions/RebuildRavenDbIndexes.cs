using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class RebuildRavenDbIndexes : RequestHandler<RebuildRavenDbIndexes.Request, Alert>
    {
        private readonly IRavenDocumentStoreInitializer _ravenDocumentStoreInitializer;

        [System.Diagnostics.DebuggerStepThrough]
        public RebuildRavenDbIndexes(
            IRavenDocumentStoreInitializer ravenDocumentStoreInitializer)
        {
            _ravenDocumentStoreInitializer = ravenDocumentStoreInitializer;
        }

        private Alert Rebuild()
        {
            _ravenDocumentStoreInitializer.RebuildIndexes();
            RavenDbRepository.WaitForNonStaleIndexes();
            return Alert.Success("Successfully created indexes.");
        }

        protected override Alert Handle(Request request)
        {
            return Rebuild();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}