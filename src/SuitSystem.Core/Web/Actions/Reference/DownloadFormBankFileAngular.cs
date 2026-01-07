using System;
using System.IO;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DownloadFormBankFileAngular : RequestHandler<DownloadFormBankFileAngular.Request, RouteInfo>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        public static readonly string FileDownloadKey = nameof(DownloadFormBankFileAngular);

        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadFormBankFileAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private RouteInfo DownloadFile()
        {
            string fileNameWithoutExtension = null;
            FileDownloadModel2 fileDownloadModel = null;
            try
            {
                fileDownloadModel = _mediator.TryGetEntryFromSession<FileDownloadModel2>(FileDownloadKey);
                _mediator.Send(new RemoveEntryFromSession.Request(FileDownloadKey));
                if (fileDownloadModel is null || string.IsNullOrEmpty(fileDownloadModel.Path))
                {
                    return new RouteInfo
                    {
                        Alert = Alert.Failure(FileNotExistsErrorMessage)
                    };
                }

                var formBank = _ravenDbRepository.Get<RavenForm>(fileDownloadModel.EntityId);
                // ReSharper disable once PossibleNullReferenceException
                var path = _mediator.Send(new GetDirectoryStructureForFile.Request(formBank.FormId)).Result; // throws if missing
                var filePath = _mediator.Send(new GetStorageDirectory.Request(Core.Constants.FilePaths.UploadFormsBankDirectory, path)).Result;
                filePath = Path.Combine(filePath, formBank.FormId, fileDownloadModel.Path);
                fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
                var fileExtension = Path.GetExtension(fileDownloadModel.Name);
                var originalFileWithoutDots = fileNameWithoutExtension.Replace(".", " ");

                var fileDownloadInfo = new FileDownloadInfo(filePath, fileDownloadModel.EntityType, $"{originalFileWithoutDots}.{fileExtension}");

                return new RouteInfo
                {
                    File = new QueuedFileResultData(fileDownloadInfo)
                };
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Cannot find the " + fileNameWithoutExtension + " file", exception);
                return new RouteInfo
                {
                    Alert = Alert.Failure("Cannot find the " + (fileDownloadModel?.Name ?? "") + " file, please try again.")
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