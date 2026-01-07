using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;
using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateUploadedFile : RequestHandler<UpdateUploadedFile.Request, Tuple<string, Alert>>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private readonly IMediator _mediator;
        private readonly IRepository _repository;
        private readonly ISaveService _saveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateUploadedFile(
            IRepository repository,
            IMediator mediator,
            ISaveService saveService,
            ISystemService systemService)
        {
            _repository = repository;
            _mediator = mediator;
            _saveService = saveService;
            _systemService = systemService;
        }

        private Tuple<string, Alert> Update(Request request)
        {
            if (string.IsNullOrEmpty(request.File.FileDescription))
            {
                return new Tuple<string, Alert>(null, Alert.Failure("File Description cannot be blank."));
            }

            if (!request.File.Url.Contains("."))
            {
                return new Tuple<string, Alert>(null, Alert.Failure(FileNotExistsErrorMessage));
            }

            if (request.File.FileTypeSelectedValue is null)
            {
                return new Tuple<string, Alert>(null, Alert.Failure("Please select a file type."));
            }

            var descriptionCheckResult = UploadBankruptcyFileReact.IsValidFileDescription(request.File.FileDescription);
            if (!descriptionCheckResult.IsSuccess())
            {
                return new Tuple<string, Alert>(null, descriptionCheckResult);
            }

            var fileNameParts = new StoredFileNameParts(request.File.Url);
            var fileUploadFor = FileUploadCaseType.GetFor(request.EntityType).OrDefault();
            var newFileDescription = _mediator.Send(new RemoveInvalidCharactersFromFilePath.Request(request.File.FileDescription)).Result;
            var newLegalDocument = _mediator.TryGetLegalDocument(request.File.FileTypeSelectedValue.Id) ?? _repository.Get(new GetLegalDocumentByBaseFileNameQuery("other"));

            if (!int.TryParse(request.Id, out var fileId))
            {
                return new Tuple<string, Alert>(null, Alert.GetInvalidIdAlert(request.Id));
            }

            fileNameParts.CaseId = fileUploadFor.GetFileNameDetails(_mediator, fileId).Id;
            fileNameParts.BaseFileName = newLegalDocument.BaseFileName;
            fileNameParts.FileDescription = newFileDescription;
            fileNameParts.IsStamped = request.File.Stamped;
            var newFileName = fileNameParts.ToString();

            if (request.File.Url == newFileName)
            {
                return new Tuple<string, Alert>(request.File.Url, Alert.Success("No change done."));
            }

            var notification = Rename(fileUploadFor, request.File.Url, fileId, newFileName);
            if (!notification.Item2.IsValid)
            {
                return new Tuple<string, Alert>(null, notification.Item2.ToAlert());
            }

            var fileCreateDetails = notification.Item1;

            var fileDetails = _mediator.Send(new GetFileDetails.Request(newFileName, fileUploadFor, fileId)).Result;
            fileDetails.createDate = fileCreateDetails.CreateDate;
            fileDetails.createdBy = fileCreateDetails.CreatedBy;
            return new Tuple<string, Alert>(newFileName, Alert.Success($"New File Details {newFileDescription}({newLegalDocument.Name}) was successfully saved."));
        }

        private Tuple<FileCreateDetails, Notification> Rename(FileUploadCaseType fileUploadCaseTypeFor, string fileUploadModelDetails, int fileUploadModelId, string newFileName)
        {
            var fileNameDetails = fileUploadCaseTypeFor.GetFileNameDetails(_mediator, fileUploadModelId);
            var directoryStructure = _mediator.Send(new GetDirectoryStructureForFile.Request(fileNameDetails.Id, fileNameDetails.CreateDate)).Result;

            using (new AppPoolUserImpersonator())
            {
                var filePath = Path.Combine(_mediator.Send(new GetStorageDirectory.Request(fileUploadCaseTypeFor.BaseDirectoryKey, directoryStructure)).Result, fileUploadModelDetails);
                if (!_mediator.FileExists(filePath))
                {
                    return new Tuple<FileCreateDetails, Notification>(null, Notification.ErrorFor("File with that key does not exist."));
                }

                var newFilePath = Path.Combine(_mediator.Send(new GetStorageDirectory.Request(fileUploadCaseTypeFor.BaseDirectoryKey, directoryStructure)).Result, newFileName);
                if (_mediator.FileExists(newFilePath))
                {
                    return new Tuple<FileCreateDetails, Notification>(null, Notification.ErrorFor("File with the name and file type already exists. Consider a different file name or type."));
                }

                _mediator.Send(new CopyFile.Request(filePath, newFilePath, false, true)).Wait();
            }

            var fileCreateDetails = fileUploadCaseTypeFor.SaveFileRenameCaseEvent(_repository, _saveService, _systemService, _mediator, fileUploadModelId, fileUploadModelDetails, newFileName);
            return new Tuple<FileCreateDetails, Notification>(fileCreateDetails, Notification.Empty);
        }

        protected override Tuple<string, Alert> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new Tuple<string, Alert>(null, alert);
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<string, Alert>>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(FileUploadCaseType))]
            public string EntityType { get; set; }
            [TsNotNull, NotNull]
            public FileAngularModel File { get; set; } = new FileAngularModel();
        }
    }

}