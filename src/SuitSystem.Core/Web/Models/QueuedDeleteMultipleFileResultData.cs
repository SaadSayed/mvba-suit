using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models
{
    public class QueuedDeleteMultipleFileResultData
    {
        public System.Collections.Generic.IReadOnlyList<FileDownloadInfo> FileDownloadInfo { get; }
        public IRavenDbMessageRepository RavenDbMessageRepository { get; }
        public IMediator Mediator { get; }

        public QueuedDeleteMultipleFileResultData(
            System.Collections.Generic.IReadOnlyList<FileDownloadInfo> fileDownloadInfo,
            IRavenDbMessageRepository ravenDbMessageRepository,
            IMediator mediator)
        {
            FileDownloadInfo = fileDownloadInfo;
            RavenDbMessageRepository = ravenDbMessageRepository;
            Mediator = mediator;
        }
    }
}