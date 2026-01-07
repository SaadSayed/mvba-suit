using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetAndDeleteFileDownloadInfoStoredInSession : RequestHandler<GetAndDeleteFileDownloadInfoStoredInSession.Request, FileDownloadInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAndDeleteFileDownloadInfoStoredInSession(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        protected override FileDownloadInfo Handle(Request request)
        {
            var fileInfo = _mediator.TryGetEntryFromSession<FileDownloadInfo>(request.Key);
            if (fileInfo is null)
                return null;
            _mediator.Send(new RemoveEntryFromSession.Request(request.Key));
            return fileInfo;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FileDownloadInfo>
        {
            public Request(string key)
            {
                Key = key;
            }

            public string Key { get; }
        }
    }
}