using System;
using System.Linq;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UploadBankruptcyFileReact : RequestHandler<UploadBankruptcyFileReact.Request, ReactResponseModel<FileReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UploadBankruptcyFileReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<FileReactModel> UploadFile(string fileDescription, string bankruptcyCaseId, bool isPublic, bool isStamped, string fileTypeId, IHttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
        {
            var addNewFileModel = new AddNewFileModel
            {
                IsPublic = isPublic,
                FileDescription = fileDescription,
                EntityType = FileUploadCaseType.BankruptcyCase.Key,
                FileName = httpPostedFileBaseWrapper.FileName,
                Id = bankruptcyCaseId.ToInt32(), // checked
                Stamped = isStamped,
                FileType = new SelectedValueWithId
                {
                    Id = fileTypeId.ToInt32() // checked
                }
            };
            var request = new SaveUploadedFile.Request(addNewFileModel, httpPostedFileBaseWrapper);

            var response = _mediator.Send(request).Result;

            if (!response.IsSuccess())
            {
                return new ReactResponseModel<FileReactModel>(null, response);
            }
            var legalDocument = _mediator.GetLegalDocument(fileTypeId.ToInt32());
            var legalDocumentKey = legalDocument.Id.ToString();

            var filesResult = _mediator.Send(new ListBankruptcyFilesReact.Request(bankruptcyCaseId)).Result;
            var files = filesResult.Items;
            var currentUser = _mediator.CurrentUser();
            var expected = new KeyAndDescriptionReactModel(currentUser);
            var filesUploadedByCurrentUser = files.Where(x => x.LastUpdatedBy.Key == expected.Key).ToList();
            var filesWithMatchingDescription = filesUploadedByCurrentUser.Where(x => x.FileDescription == fileDescription).ToList();
            var filesWithMatchingType = filesWithMatchingDescription.Where(x => x.FileType.Key == legalDocumentKey).ToList();
            var model = filesWithMatchingType.FirstOrDefault();
            if (model is null)
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure("Could not get file details after upload."));
            }

            return new ReactResponseModel<FileReactModel>(model, response);
        }

        protected override ReactResponseModel<FileReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<FileReactModel>(null, alert);
            }
            if (request.File.HavePostedFile)
            {
                if (request.File.FileName.IsNullOrEmpty(true))
                {
                    return new ReactResponseModel<FileReactModel>(null, Alert.Failure("Error uploading the file. Please select a file."));
                }
            }

            if (request.File.FileName is null)
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure("Error uploading the file. Could not retrieve the file name.", 400));
            }

            var extension = Path.GetExtension(request.File.FileName);
            if (string.IsNullOrEmpty(extension))
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure("The file name must have a file extension, i.e. .pdf, .txt, .docx, etc.", 422));
            }

            var descriptionCheckResult = UploadBankruptcyFileReact.IsValidFileDescription(request.FileDescription);
            if (!descriptionCheckResult.IsSuccess())
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure(descriptionCheckResult.Text, 422));
            }

            if (request.File.ContentLength <= 0)
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure("Error uploading the file.", 400));
            }
            return UploadFile(request.FileDescription, request.BankruptcyCaseId, request.IsPublic, request.IsStamped, request.FileTypeId, request.File);
        }

        public static readonly char[] ForbiddenFileSystemChars = { '\\', '/', ':', '*', '?', '"', '<', '>', '|' };
        public const int MaxFileDescriptionLength = 75;
        public static Alert IsValidFileDescription(string description)
        {
            // 1. Check for empty or whitespace
            if (string.IsNullOrWhiteSpace(description))
            {
                return Alert.Failure("File description cannot be empty or whitespace.");
            }

            // 2. Check length restriction
            if (description.Length > MaxFileDescriptionLength)
            {
                return Alert.Failure($"File description exceeds the maximum allowed length of {MaxFileDescriptionLength} characters.");
            }

            var presentForbiddenChars = description
                .Where(ch => ForbiddenFileSystemChars.Contains(ch))
                .Distinct()
                .Select(c => $"'{c}'") // Format each character
                .ToList();
            if (presentForbiddenChars.Any())
            {
                // Join only the characters that were found in the description for the error message
                var forbiddenString = string.Join(" ", presentForbiddenChars);

                return Alert.Failure($"File description contains invalid characters: {forbiddenString}.");
            }

            return Alert.Success("File description is valid.");
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<FileReactModel>>
        {
            public Request(string fileDescription, string bankruptcyCaseId, bool isPublic, bool isStamped, string fileTypeId, HttpPostedFileBaseWrapper file)
            {
                File = file;
                FileDescription = fileDescription;
                BankruptcyCaseId = bankruptcyCaseId;
                IsPublic = isPublic;
                IsStamped = isStamped;
                FileTypeId = fileTypeId;
            }

            public bool IsPublic { get; }
            public bool IsStamped { get; }

            [TsNotNull, NotNull]
            public IHttpPostedFileBaseWrapper File { get; }
            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            public string FileDescription { get; }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Digits)]
            public string FileTypeId { get; }
        }
    }
}