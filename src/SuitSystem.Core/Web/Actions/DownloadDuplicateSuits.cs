using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadDuplicateSuits : RequestHandler<DownloadDuplicateSuits.Request, RouteInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadDuplicateSuits(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private RouteInfo Download()
        {
            var records = _repository.ExecuteRawSqlQuery(new DuplicateSuitsRawSqlQuery());
            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;

            var fileInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, "DuplicateSuits.csv");
            return new RouteInfo
            {
                File = _mediator.Send(new DownloadAndDelete.Request(fileInfo)).Result
            };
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