using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DownloadMassMailDefaultsCsvFile : RequestHandler<DownloadMassMailDefaultsCsvFile.Request, RouteInfo>
    {
        public const string SessionKey = nameof(DownloadMassMailDefaultsCsvFile);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadMassMailDefaultsCsvFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(SessionKey, "Mass Mail Defaults")).Result;
        }

        protected override RouteInfo Handle(Request request)
        {
            return Download();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
        }
    }
}