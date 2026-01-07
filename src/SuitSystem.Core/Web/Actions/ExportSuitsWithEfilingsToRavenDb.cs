using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ExportSuitsWithEfilingsToRavenDb : RequestHandler<ExportSuitsWithEfilingsToRavenDb.Request, Alert>
    {
        private static Alert Export()
        {
            var result = CaseIndexer.ForceExportSuitsWithRecentEFilingsToRavenDb();
            return result;
        }

        protected override Alert Handle(Request request)
        {
            return Export();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}