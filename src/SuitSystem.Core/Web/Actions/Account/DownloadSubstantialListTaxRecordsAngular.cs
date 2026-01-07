using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class DownloadSubstantialListTaxRecordsAngular : RequestHandler<DownloadSubstantialListTaxRecordsAngular.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadSubstantialListTaxRecordsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(WriteDataloadTaxRecordCsv.SessionKey, "Tax Record Export")).Result;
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