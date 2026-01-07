using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadStatisticsAngular : RequestHandler<DownloadStatisticsAngular.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadStatisticsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(CreateStatisticsReportFile.SessionKey, "Statistics Report")).Result;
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