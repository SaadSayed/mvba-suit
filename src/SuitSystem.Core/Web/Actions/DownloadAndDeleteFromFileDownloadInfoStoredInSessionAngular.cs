using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular : RequestHandler<DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request, RouteInfo>
    {
        private readonly IMediator _mediator;

        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular(
            IRavenDbMessageRepository ravenDbMessageRepository,
            IMediator mediator)
        {
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _mediator = mediator;
        }

        private RouteInfo Exec(string sessionKey, string fileDescriptionForUserErrorMessage)
        {
            var fileDownloadInfo = _mediator.GetAndDeleteFileDownloadInfoStoredInSession(sessionKey);
            if (fileDownloadInfo is null)
            {
                throw new Exception("Cannot find the " + fileDescriptionForUserErrorMessage + " file, please try again.");
            }

            return new RouteInfo
            {
                File = new QueuedDeleteFileResultData(fileDownloadInfo, _ravenDbMessageRepository, _mediator)
            };
        }

        protected override RouteInfo Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }
            return Exec(
                request.SessionKey,
                request.FileDescriptionForUserErrorMessage);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            public Request(string sessionKey, string fileDescriptionForUserErrorMessage)
            {
                SessionKey = sessionKey;
                FileDescriptionForUserErrorMessage = fileDescriptionForUserErrorMessage;
            }

            [TsNotNull, NotNull]
            public string SessionKey { get; }
            [TsNotNull, NotNull]
            public string FileDescriptionForUserErrorMessage { get; }
        }
    }
}