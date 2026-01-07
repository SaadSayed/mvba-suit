using System;
using System.IO;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadEntityFile : RequestHandler<DownloadEntityFile.Request, RouteInfo>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadEntityFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo DownloadFile(string directoryPath, string fileDownloadKey)
        {
            string fileNameWithoutExtension = null;
            FileDownloadModel2 fileDownloadModel = null;
            try
            {
                fileDownloadModel = _mediator.TryGetEntryFromSession<FileDownloadModel2>(fileDownloadKey);
                _mediator.Send(new RemoveEntryFromSession.Request(fileDownloadKey));
                if (fileDownloadModel is null || string.IsNullOrEmpty(fileDownloadModel.Path))
                {
                    return new RouteInfo
                    {
                        Alert = Alert.Failure(FileNotExistsErrorMessage)
                    };
                }

                var filePath = _mediator.Send(new GetStorageDirectory.Request(directoryPath, _mediator.Send(new GetDirectoryStructureForFile.Request(fileDownloadModel.EntityId)).Result)).Result;
                filePath = Path.Combine(filePath, fileDownloadModel.EntityId, fileDownloadModel.Path);
                fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
                var fileDownloadInfo = new FileDownloadInfo(filePath, fileDownloadModel.EntityType, fileDownloadModel.Name);

                return new RouteInfo
                {
                    File = new QueuedFileResultData(fileDownloadInfo)
                };
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Cannot find the " + (fileNameWithoutExtension ?? "") + " file", exception);
                return new RouteInfo
                {
                    Alert = Alert.Failure("Cannot find the " + (fileDownloadModel?.Name ?? "") + " file, please try again.")
                };
            }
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
            return DownloadFile(request.DirectoryPath, request.FileDownloadKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            public Request(string directoryPath, string fileDownloadKey)
            {
                DirectoryPath = directoryPath;
                FileDownloadKey = fileDownloadKey;
            }

            [TsNotNull, NotNull]
            public string DirectoryPath { get; }
            [TsNotNull, NotNull]
            public string FileDownloadKey { get; }
        }
    }
}