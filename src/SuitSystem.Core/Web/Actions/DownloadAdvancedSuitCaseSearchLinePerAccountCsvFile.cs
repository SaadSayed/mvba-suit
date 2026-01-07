using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadAdvancedSuitCaseSearchLinePerAccountCsvFile : RequestHandler<DownloadAdvancedSuitCaseSearchLinePerAccountCsvFile.Request, RouteInfo>
    {
        public const string SessionKey = nameof(DownloadAdvancedSuitCaseSearchLinePerAccountCsvFile);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadAdvancedSuitCaseSearchLinePerAccountCsvFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(SessionKey, "Advanced Case Search Export")).Result;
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