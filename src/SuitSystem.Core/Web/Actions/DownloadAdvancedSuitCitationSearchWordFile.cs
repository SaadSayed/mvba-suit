using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadAdvancedSuitCitationSearchWordFile : RequestHandler<DownloadAdvancedSuitCitationSearchWordFile.Request, RouteInfo>
    {
        public const string SessionKey = nameof(DownloadAdvancedSuitCitationSearchWordFile);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadAdvancedSuitCitationSearchWordFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(SessionKey, "Advanced Citation Search Results")).Result;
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