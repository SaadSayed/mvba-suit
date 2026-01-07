using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models
{
    public class QueuedDeleteFileResultData
    {
        public FileDownloadInfo FileDownloadInfo { get; }
        public IRavenDbMessageRepository RavenDbMessageRepository { get; }
        public IMediator Mediator { get; }

        public QueuedDeleteFileResultData(
            FileDownloadInfo fileDownloadInfo,
            IRavenDbMessageRepository ravenDbMessageRepository,
            IMediator mediator)
        {
            FileDownloadInfo = fileDownloadInfo;
            RavenDbMessageRepository = ravenDbMessageRepository;
            Mediator = mediator;
        }
    }
}