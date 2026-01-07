using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SaveFormsBankFile : RequestHandler<SaveFormsBankFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveFormsBankFile(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Save(IHaveCreateFormsFileFields model, IHttpPostedFileBaseWrapper file)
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
                return SaveFile(file, model.Id, model.FileName);
            }

            return Alert.Failure("Error uploading the file.");
        }

        private Alert SaveFile(IHttpPostedFileBaseWrapper file, string id, string formBankFileName)
        {
            var originalFileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
            if (originalFileNameWithoutExtension is null)
            {
                return Alert.Failure("Error uploading the file. Could not retrieve the file name.");
            }

            var fileExtension = Path.GetExtension(file.FileName);

            var hash = file.Bytes.GetHashForUseInFileName();
            var originalFileWithoutDots = originalFileNameWithoutExtension.Replace(".", " ");
            var form = _ravenDbRepository.Get<RavenForm>(id) ?? new RavenForm();
            form.FileName = formBankFileName;
            _ravenDbSaveService.Save(form);
            var fileName = $"{form.FormId}.{originalFileWithoutDots}.{hash}{fileExtension}";
            if (fileName.Length > StoredFileNameParts.MaxFileNameLength)
            {
                // try to keep the file name + directory path from exceeding Windows maximum of 255 chars
                var maxLength = fileName.Length - StoredFileNameParts.MaxFileNameLength;
                var shorterFileName = originalFileWithoutDots.Substring(0, Math.Max(1, maxLength));
                fileName = $"{form.FormId}.{shorterFileName}.{hash}{fileExtension}";
            }

            var directoryStructureForFile = _mediator.Send(new GetDirectoryStructureForFile.Request(form.FormId)).Result;
            SaveFile(file, directoryStructureForFile, form.FormId, fileName);
            return Alert.Success("Successfully uploaded the file");
        }

        private void SaveFile(IHttpPostedFileBaseWrapper file, string directoryStructureForFile, string id, string fileName)
        {
            using (new AppPoolUserImpersonator())
            {
                var storageDirectory = _mediator.Send(new GetStorageDirectory.Request(Core.Constants.FilePaths.UploadFormsBankDirectory, directoryStructureForFile)).Result;
                storageDirectory = Path.Combine(storageDirectory, id);
                var filePath = CreateDirectory(storageDirectory);
                var path = Path.Combine(filePath, fileName);
                file.SaveAs(path);
            }
        }

        private string CreateDirectory(string directory)
        {
            _mediator.Send(new CreateDirectory.Request(directory)).Wait();
            return directory;
        }

        protected override Alert Handle(Request request)
        {
            return Save(request.Model, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHaveCreateFormsFileFields model, IHttpPostedFileBaseWrapper file)
            {
                Model = model;
                File = file;
            }

            public IHaveCreateFormsFileFields Model { get; }
            public IHttpPostedFileBaseWrapper File { get; }
        }
    }
}