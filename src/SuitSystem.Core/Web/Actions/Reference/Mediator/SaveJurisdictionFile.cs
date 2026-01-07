using System;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveJurisdictionFile : RequestHandler<SaveJurisdictionFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveJurisdictionFile(
            IMediator mediator,
            ISystemService systemService,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _systemService = systemService;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Save(FileModel model, HttpPostedFileBaseWrapper file)
        {
            var fileDetail = new FileDetail();
            if (file?.HavePostedFile == true)
            {
                fileDetail.name = file.FileName;
                fileDetail.size = file.ContentLength;
                fileDetail.type = file.ContentType;
                if (file.FileName.IsNullOrEmpty(true))
                {
                    return Alert.Failure("Error uploading the file. Please select a file.");
                }
            }

            if (file?.FileName is null)
            {
                return Alert.Failure("Error uploading the file. Could not retrieve the file name.");
            }

            if (file.ContentLength > 0)
            {
                var fileUploadDetails = new[]
                {
                    model.FileName, model.FileDescription
                };

                return SaveFile(file, model.Key, model.IsPublic, fileUploadDetails);
            }

            return Alert.Failure("Error uploading the file.");
        }

        private Alert SaveFile(HttpPostedFileBaseWrapper file, string key, bool isPublic, IReadOnlyList<string> fileUploadDetails)
        {
            var originalFileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
            if (originalFileNameWithoutExtension is null)
            {
                return Alert.Failure("Error uploading the file. Could not retrieve the file name.");
            }

            var fileExtension = Path.GetExtension(file.FileName);

            var hash = file.Bytes.GetHashForUseInFileName();
            var originalFileWithoutDots = originalFileNameWithoutExtension.Replace(".", " ");
            var jurisdiction = _mediator.GetJurisdiction(key);

            var currentDate = _systemService.CurrentDateTime;
            var jurisdictionFile = new RavenJurisdictionFile
            {
                CreateDate = currentDate,
                CreatedBy = _mediator.CurrentUser().LoginName,
                FileName = $"{originalFileWithoutDots}{fileExtension}",
                IsPublic = isPublic,
                Description = fileUploadDetails[1],
                JurisdictionKey = jurisdiction.JurisdictionCode,
                FileId = $"{jurisdiction.JurisdictionCode}_{_systemService.CurrentDateTime.Ticks.ToString()}"
            };
            _ravenDbSaveService.Save(jurisdictionFile);
            _mediator.Send(new SaveEntityFile.Request(file, Core.Constants.FilePaths.UploadJurisdictionDocumentsDirectory, jurisdiction.Key, jurisdictionFile.FileId, hash, originalFileWithoutDots, fileExtension)).Wait();
            return Alert.Success("Successfully uploaded the file");
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Model, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(FileModel model, HttpPostedFileBaseWrapper file)
            {
                Model = model;
                File = file;
            }

            public FileModel Model { get; }
            public HttpPostedFileBaseWrapper File { get; }
        }
    }
}