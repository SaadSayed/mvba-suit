using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadBatchDelinquentTaxStatementsAngular : RequestHandler<DownloadBatchDelinquentTaxStatementsAngular.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadBatchDelinquentTaxStatementsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            return _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateDelinquentTaxStatementForMultipleAccounts.SessionKey, "DelinquentTaxStatement")).Result;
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