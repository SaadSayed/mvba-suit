using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateUploadedDocumentAngular : RequestHandler<CreateUploadedDocumentAngular.Request, SessionModel>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [DebuggerStepThrough]
        public CreateUploadedDocumentAngular(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        private SessionModel Create(Request request, int intId)
        {
            var key = $"FileUpload_{_mediator.CurrentUser().LoginName}_{_systemService.CurrentDateTime.DisplayAs_19760923_UNDERSCORE_211532()}";
            var toSave = new AddNewFileModel
            {
                Id = intId,
                Key = request.Key,
                FileDescription = request.FileDescription,
                FileName = request.FileName,
                FileType = request.FileType,
                IsPublic = request.IsPublic,
                Stamped = request.Stamped,
                EntityType = request.EntityType
            };
            _mediator.Send(new AddEntryToSession.Request(key, toSave)).Wait();
            var sessionModel = new SessionModel(key)
            {
                Alert = Alert.Success("Saved file details")
            };
            return sessionModel;
        }

        protected override SessionModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SessionModel
                {
                    Alert = alert
                };
            }
            if (!int.TryParse(request.Id, out var intId))
            {
                return new SessionModel
                {
                    Alert = Alert.GetInvalidIdAlert(request.Id)
                };
            }

            var descriptionCheckResult = UploadBankruptcyFileReact.IsValidFileDescription(request.FileDescription);
            if (!descriptionCheckResult.IsSuccess())
            {
                return new SessionModel
                {
                    Alert = descriptionCheckResult
                };
            }

            return Create(request, intId);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SessionModel>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNull, CanBeNull]
            public string Key { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(FileUploadCaseType))]
            public string EntityType { get; set; } = "";
            [TsNotNull, NotNull]
            public SelectedValueWithId FileType { get; set; } = new SelectedValueWithId();
            [TsNull, CanBeNull]
            public string FileDescription { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string FileName { get; set; } = "";
            public bool Stamped { get; set; }
            public bool IsPublic { get; set; }
        }
    }
}