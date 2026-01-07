using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;
using MvbaCore.Services;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class SaveUploadedFile : RequestHandler<SaveUploadedFile.Request, Alert>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string FileTypeCannotBeEmptyPleaseSelectAFileTypeAndTryAgainMessage = "File Type cannot be blank. Please select a file type and try again.";

        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveUploadedFile(
            IMediator mediator,
            IRepository repository,
            ISaveService saveService,
            ISystemService systemService)
        {
            _mediator = mediator;
            _repository = repository;
            _saveService = saveService;
            _systemService = systemService;
        }

        private Alert Save(AddNewFileModel model, IHttpPostedFileBaseWrapper file)
        {
            var fileDetail = new FileDetail();
            var fileName = file?.FileName;

            if (file?.HavePostedFile == true)
            {
                fileDetail.name = fileName;
                fileDetail.size = file.ContentLength;
                fileDetail.type = file.ContentType;
                if (fileName.IsNullOrEmpty(true))
                {
                    return Alert.Failure("Error uploading the file. Please select a file.");
                }
            }

            fileDetail.stamped = model.Stamped;

            if (fileName is null)
            {
                return Alert.Failure("Error uploading the file. Could not retrieve the file name.");
            }

            if (model.FileType.Id == 0)
            {
                return Alert.Failure(FileTypeCannotBeEmptyPleaseSelectAFileTypeAndTryAgainMessage);
            }

            var descriptionCheckResult = UploadBankruptcyFileReact.IsValidFileDescription(model.FileDescription);
            if (!descriptionCheckResult.IsSuccess())
            {
                return descriptionCheckResult;
            }

            if (file.ContentLength > 0)
            {
                var fileUploadDetails = new[]
                {
                    GenerateAndSaveSuitTemplate.GetSanitizedFileName(model.FileName), model.FileType.Id.ToString(), model.FileDescription
                };

                SaveFile(file, model.EntityType, model.Id, model.Stamped, fileUploadDetails, fileDetail);
            }
            else
            {
                return Alert.Failure("Error uploading the file.");
            }

            return Alert.Success("Successfully uploaded the file");
        }

        private void SaveFile(IHttpPostedFileBaseWrapper file, string modelFileUploadForEntity, int modelId, bool modelStampedT, IReadOnlyList<string> fileUploadDetails, FileDetail fileDetail)
        {
            var fileUploadFor = FileUploadCaseType.GetFor(modelFileUploadForEntity).OrDefault();
            var fileNameDetails = fileUploadFor.GetFileNameDetails(_mediator, modelId);

            var sanitizedFileName = GenerateAndSaveSuitTemplate.GetSanitizedFileName(file.FileName);
            var originalFileNameWithoutExtension = string.IsNullOrEmpty(fileUploadDetails[2]) ? sanitizedFileName : fileUploadDetails[2];
            var fileExtension = Path.GetExtension(sanitizedFileName);

            LegalDocument legalDocument = null;
            if (int.TryParse(fileUploadDetails[1], out var id))
            {
                legalDocument = _mediator.TryGetLegalDocument(id);
            }

            if (legalDocument is null)
            {
                legalDocument = _repository.Get(new GetLegalDocumentByBaseFileNameQuery("other"));
            }

            var hash = file.Bytes.GetHashForUseInFileName();
            var originalFileDescriptionWithoutDots = originalFileNameWithoutExtension.Replace(".", " ");

            var storedFileNameParts = new StoredFileNameParts
            {
                CaseId = fileNameDetails.Id,
                BaseFileName = legalDocument.BaseFileName,
                FileDescription = originalFileDescriptionWithoutDots,
                FileHash = hash,
                IsStamped = modelStampedT,
                FileExtension = fileExtension
            };

            var fileName = storedFileNameParts.ToString();

            var directoryStructureForFile = _mediator.Send(new GetDirectoryStructureForFile.Request(fileNameDetails.Id, fileNameDetails.CreateDate)).Result;
            var path = SaveFile(file, fileUploadFor, directoryStructureForFile, fileName);
            fileDetail.fileType = legalDocument.Name;
            fileDetail.name = $"{originalFileNameWithoutExtension}{fileExtension}";
            fileDetail.nameWithoutExtension = originalFileNameWithoutExtension;
            fileDetail.url = fileName.Replace("&", "amp;");
            fileDetail.path = path;
            fileDetail.fileUploadFor = fileUploadFor.Key;
            fileUploadFor.SaveFileUploadCaseEvent(_repository, _saveService, _systemService, _mediator, modelId, fileName);
        }

        private string SaveFile(IHttpPostedFileBaseWrapper file, FileUploadCaseType fileUploadCaseType, string directoryStructureForFile, string fileName)
        {
            using (new AppPoolUserImpersonator())
            {
                var filePath = CreateDirectory(_mediator.Send(new GetStorageDirectory.Request(fileUploadCaseType.BaseDirectoryKey, directoryStructureForFile)).Result);
                var path = Path.Combine(filePath, fileName);
                try
                {
                    file.SaveAs(path);
                }
                catch (IOException exception)
                {
                    if (exception.Message.Contains("is being used by another process"))
                    {
                        new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(10));
                        file.SaveAs(path);
                    }
                    else
                    {
                        throw;
                    }
                }

                return path;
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
            public Request(AddNewFileModel model, IHttpPostedFileBaseWrapper file)
            {
                Model = model;
                File = file;
            }

            public AddNewFileModel Model { get; }
            public IHttpPostedFileBaseWrapper File { get; }
        }
    }
}