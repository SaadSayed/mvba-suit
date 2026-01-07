using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ExportBankruptciesToRavenDb : RequestHandler<ExportBankruptciesToRavenDb.Request, Alert>
    {
        private static Alert Export(bool force)
        {
            var result = CaseIndexer.ExportBankruptciesToRavenDb(force);
            return result;
        }

        protected override Alert Handle(Request request)
        {
            return Export(request.Force);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(bool force = false)
            {
                Force = force;
            }

            public bool Force { get; }
        }
    }
}