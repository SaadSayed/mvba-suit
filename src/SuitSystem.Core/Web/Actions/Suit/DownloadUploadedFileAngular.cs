using System;
using System.IO;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DownloadUploadedFileAngular : RequestHandler<DownloadUploadedFileAngular.Request, RouteInfo>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        public static readonly string FileDownloadKey = nameof(DownloadUploadedFileAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadUploadedFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo DownloadFile()
        {
            string fileNameWithoutExtension = null;

            try
            {
                var fileDownloadModel = _mediator.TryGetEntryFromSession<FileDownloadModel2>(FileDownloadKey);
                _mediator.Send(new RemoveEntryFromSession.Request(FileDownloadKey));
                if (fileDownloadModel is null || string.IsNullOrEmpty(fileDownloadModel.Path))
                {
                    return new RouteInfo
                    {
                        Alert = Alert.Failure(FileNotExistsErrorMessage)
                    };
                }

                var partialPath = fileDownloadModel.Path;
                var controlNumber = partialPath.Split('.')[0];
                var fileUploadFor = FileUploadCaseType.GetFor(fileDownloadModel.EntityType).OrDefault();
                var fileNameDetails = fileUploadFor.GetFileNameDetailsByControlNumber(_mediator, controlNumber);
                var directoryStructure = _mediator.Send(new GetDirectoryStructureForFile.Request(fileNameDetails.Id, fileNameDetails.CreateDate)).Result;
                var filePath = Path.Combine(_mediator.Send(new GetStorageDirectory.Request(fileUploadFor.BaseDirectoryKey, directoryStructure)).Result, partialPath);

                fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
                var fileDownloadInfo = new FileDownloadInfo(filePath, fileDownloadModel.FileType, fileDownloadModel.Name);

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
                    Alert = Alert.Failure("Cannot find the " + (fileNameWithoutExtension ?? "") + " file, please try again.")
                };
            }
        }

        protected override RouteInfo Handle(Request request)
        {
            return DownloadFile();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
        }
    }
}