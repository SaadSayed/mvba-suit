using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DownloadAdvancedBankruptcyCaseSearchCsvFileAngular : RequestHandler<DownloadAdvancedBankruptcyCaseSearchCsvFileAngular.Request, RouteInfo>
    {
        public const string SessionKey = nameof(DownloadAdvancedBankruptcyCaseSearchCsvFileAngular);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadAdvancedBankruptcyCaseSearchCsvFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(SessionKey, "Advanced Bankruptcy Case Search Export")).Result;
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