using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyFileReact : RequestHandler<UpdateBankruptcyFileReact.Request, ReactResponseModel<FileReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyFileReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<FileReactModel> UpdateFile(string fileDescription, string bankruptcyCaseId, bool isStamped, string fileTypeId, string urlSafeKey)
        {
            var fileNameParts = ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(urlSafeKey);
            if (fileNameParts.Item1 != bankruptcyCaseId)
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure("This is a file key for Case " + fileNameParts.Item1 + " not " + bankruptcyCaseId + "."));
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(bankruptcyCaseId); // checked
            var filesBefore = _mediator.Send(new ListBankruptcyFiles.Request(bankruptcyCase)).Result;

            var match = filesBefore.FirstOrDefault(x => x.fileHash == fileNameParts.Item2);
            if (match is null)
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure("This does not appear to be a valid file identifier."));
            }

            var request = new UpdateUploadedFile.Request
            {
                EntityType = FileUploadCaseType.BankruptcyCase.Key,
                Id = bankruptcyCaseId,
                File = new FileAngularModel
                {
                    FileDescription = fileDescription,
                    Stamped = isStamped,
                    FileTypeSelectedValue = new KeyValue(fileTypeId.ToInt32(), null),
                    Url = match.url
                }
            };

            var (newFileKey, alert) = _mediator.Send(request).Result;
            
            FileReactModel model = null;
            if (alert.IsSuccess())
            {
                var newUrlSafeKey = ConvertToFileReactModel.ConvertFileNameToUrlSafeFileKey(newFileKey);
                var files = _mediator.Send(new ListBankruptcyFilesReact.Request(bankruptcyCaseId)).Result;
                model = files.Items.FirstOrDefault(x => x.Key == newUrlSafeKey);
                if (model is null)
                {
                    return new ReactResponseModel<FileReactModel>(null, Alert.Failure("Could not get file details after update."));
                }
            }
            
            return new ReactResponseModel<FileReactModel>(model, alert);
        }

        protected override ReactResponseModel<FileReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<FileReactModel>(null, alert);
            }

            var descriptionCheckResult = UploadBankruptcyFileReact.IsValidFileDescription(request.FileDescription);
            if (!descriptionCheckResult.IsSuccess())
            {
                return new ReactResponseModel<FileReactModel>(null, Alert.Failure(descriptionCheckResult.Text, 422));
            }

            return UpdateFile(request.FileDescription, request.BankruptcyCaseId, request.IsStamped, request.FileTypeId, request.Key);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<FileReactModel>>
        {
            public bool IsStamped { get; set; }

            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string FileDescription { get; set; } = null;
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string BankruptcyCaseId { get; set; } = null;
            [TsNotNull, NotNull, ValidationType(typeof(LegalDocument))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string FileTypeId { get; set; } = null;
            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Key { get; set; } = null;
        }
    }
}