using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class DownloadSubstantialListExportedExcelDocumentAngular : RequestHandler<DownloadSubstantialListExportedExcelDocumentAngular.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadSubstantialListExportedExcelDocumentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(ExportSubstantialListToExcelAngular.AccountExportPath, "Account Export")).Result;
        }

        protected override RouteInfo Handle(Request request)
        {
            return Download();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
        }
    }
}