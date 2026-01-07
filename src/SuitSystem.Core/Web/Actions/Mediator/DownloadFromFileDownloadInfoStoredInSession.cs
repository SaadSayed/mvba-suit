using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class DownloadFromFileDownloadInfoStoredInSession : RequestHandler<DownloadFromFileDownloadInfoStoredInSession.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadFromFileDownloadInfoStoredInSession(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download(string sessionKey, string fileDescriptionForUserErrorMessage)
        {
            var fileDownloadInfo = _mediator.GetAndDeleteFileDownloadInfoStoredInSession(sessionKey);
            if (fileDownloadInfo is null)
            {
                throw new Exception("Cannot find the " + fileDescriptionForUserErrorMessage + " file, please try again.");
            }

            return new RouteInfo
            {
                File = new QueuedFileResultData(fileDownloadInfo)
            };
        }

        protected override RouteInfo Handle(Request request)
        {
            return Download(request.SessionKey, request.FileDescriptionForUserErrorMessage);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            public Request(string sessionKey, string fileDescriptionForUserErrorMessage)
            {
                SessionKey = sessionKey;
                FileDescriptionForUserErrorMessage = fileDescriptionForUserErrorMessage;
            }

            public string SessionKey { get; }
            public string FileDescriptionForUserErrorMessage { get; }
        }
    }
}