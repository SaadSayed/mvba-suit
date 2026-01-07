using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadAdvancedSuitCaseSearchWordFile : RequestHandler<DownloadAdvancedSuitCaseSearchWordFile.Request, RouteInfo>
    {
        public const string SessionKey = nameof(DownloadAdvancedSuitCaseSearchWordFile);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadAdvancedSuitCaseSearchWordFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(SessionKey, "Advanced Case Search Results")).Result;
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