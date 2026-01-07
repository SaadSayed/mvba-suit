using System;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveCommonDefendantFile : RequestHandler<SaveCommonDefendantFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveCommonDefendantFile(
            IMediator mediator,
            ISystemService systemService,
            ISaveService saveService)
        {
            _mediator = mediator;
            _systemService = systemService;
            _saveService = saveService;
        }

        private Alert Save(FileModel model, IHttpPostedFileBaseWrapper file)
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

                return SaveFile(file, model.Id, model.IsPublic, fileUploadDetails);
            }

            return Alert.Failure("Error uploading the file.");
        }

        private Alert SaveFile(IHttpPostedFileBaseWrapper file, int id, bool isPublic, IReadOnlyList<string> fileUploadDetails)
        {
            var originalFileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
            if (originalFileNameWithoutExtension is null)
            {
                return Alert.Failure("Error uploading the file. Could not retrieve the file name.");
            }

            var fileExtension = Path.GetExtension(file.FileName);

            var hash = file.Bytes.GetHashForUseInFileName();
            var originalFileWithoutDots = originalFileNameWithoutExtension.Replace(".", " ");
            var commonDefendant = _mediator.GetCommonDefendant(id);

            var currentDate = _systemService.CurrentDateTime;
            var commonDefendantFile = new CommonDefendantFile
            {
                CreateDate = currentDate,
                CreatedBy = _mediator.CurrentUser(),
                FileName = $"{originalFileWithoutDots}{fileExtension}",
                IsPublic = isPublic,
                Description = fileUploadDetails[1],
                CommonDefendant = commonDefendant
            };
            commonDefendant.CommonDefendantFiles.Add(commonDefendantFile);
            var alert = _saveService.Save(commonDefendantFile);

            if (alert.IsSuccess())
            {
                _mediator.Send(new SaveEntityFile.Request(file, Core.Constants.FilePaths.UploadCommonDefendantDocumentsDirectory, commonDefendant.Id.ToString(), commonDefendantFile.Id.ToString(), hash, originalFileWithoutDots, fileExtension)).Wait();
            }

            return alert.ToAlert("Successfully uploaded the file");
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Model, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(FileModel model, IHttpPostedFileBaseWrapper file)
            {
                Model = model;
                File = file;
            }

            public FileModel Model { get; }
            public IHttpPostedFileBaseWrapper File { get; }
        }
    }

    public class FileModel
    {
        public string FileName { get; set; }
        public string FileDescription { get; set; }
        public int Id { get; set; }
        public bool IsPublic { get; set; }
        public string Key { get; set; }
    }
}