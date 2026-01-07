using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using FileModel = SuitSystem.Core.Web.Actions.Reference.Mediator.FileModel;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UploadCommonDefendantFileReact : RequestHandler<UploadCommonDefendantFileReact.Request, ReactResponseModel<ReferenceFileReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UploadCommonDefendantFileReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<ReferenceFileReactModel> UploadFile(CommonDefendant commonDefendant, Request request, IHttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
        {
            var model = new FileModel
            {
                FileDescription = request.FileDescription,
                IsPublic = request.IsPublic,
                Id = commonDefendant.Id
            };
            var alert = _mediator.Send(new SaveCommonDefendantFile.Request(model, httpPostedFileBaseWrapper)).Result;
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<ReferenceFileReactModel>
                {
                    Alert = alert
                };
            }
            var match = commonDefendant.CommonDefendantFiles.First(x => x.Description == request.FileDescription);
            return new ReactResponseModel<ReferenceFileReactModel>(_mediator.Send(new ConvertToReferenceFileReactModel.Request(match)).Result, alert);
        }

        protected override ReactResponseModel<ReferenceFileReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<ReferenceFileReactModel>
                {
                    Alert = alert
                };
            }

            var presentForbiddenChars = request.FileDescription
                .Where(ch => UploadBankruptcyFileReact.ForbiddenFileSystemChars.Contains(ch))
                .Distinct()
                .Select(c => $"'{c}'") // Format each character
                .ToList();
            if (presentForbiddenChars.Any())
            {
                // Join only the characters that were found in the description for the error message
                var forbiddenString = string.Join(" ", presentForbiddenChars);

                return new ReactResponseModel<ReferenceFileReactModel>
                {
                    Alert = Alert.Failure($"File description contains invalid characters: {forbiddenString}.")
                };
            }

            var extension = Path.GetExtension(request.File.FileName);
            if (string.IsNullOrEmpty(extension))
            {
                return new ReactResponseModel<ReferenceFileReactModel>(null, Alert.Failure("The file name must have a file extension, i.e. .pdf, .txt, .docx, etc.", 422));
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.CommonDefendantId); // checked
            return  UploadFile(commonDefendant, request, request.File);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<ReferenceFileReactModel>>
        {
            public bool IsPublic { get; set; }

            [TsNotNull, NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public IHttpPostedFileBaseWrapper File { get; set; } = null;
            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            public string FileDescription { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string CommonDefendantId { get; set; } = "";
        }
    }
}