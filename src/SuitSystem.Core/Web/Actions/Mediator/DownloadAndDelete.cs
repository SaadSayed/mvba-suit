using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class DownloadAndDelete : RequestHandler<DownloadAndDelete.Request, QueuedDeleteFileResultData>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadAndDelete(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private QueuedDeleteFileResultData Download(FileDownloadInfo fileInfo)
        {
            return new QueuedDeleteFileResultData(fileInfo, _ravenDbMessageRepository, _mediator);
        }

        protected override QueuedDeleteFileResultData Handle(Request request)
        {
            return Download(request.FileInfo);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<QueuedDeleteFileResultData>
        {
            public Request(FileDownloadInfo fileInfo)
            {
                FileInfo = fileInfo;
            }

            public FileDownloadInfo FileInfo { get; }
        }
    }
}