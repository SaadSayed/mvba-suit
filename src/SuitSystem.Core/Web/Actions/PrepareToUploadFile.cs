using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using FileModel = SuitSystem.Core.Web.Actions.Reference.Mediator.FileModel;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class PrepareToUploadFile : RequestHandler<PrepareToUploadFile.Request, SessionModel>
    {
        private readonly IMediator _mediator;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public PrepareToUploadFile(
            IMediator mediator,
            ISystemService systemService)
        {
            _mediator = mediator;
            _systemService = systemService;
        }

        private SessionModel SaveUploadKey(int intId, Request request)
        {
            var model = new FileModel
            {
                Id = intId,
                FileDescription = request.FileDescription,
                FileName = request.FileName,
                IsPublic = request.IsPublic,
                Key = request.Key
            };
            var key = $"FileUpload_{request.EntityType}_{_mediator.CurrentUser().LoginName}_{_systemService.CurrentDateTime.DisplayAs_19760923_UNDERSCORE_211532()}";
            _mediator.Send(new AddEntryToSession.Request(key, model)).Wait();
            return new SessionModel(key)
            {
                Alert = Alert.Success("Saved file details")
            };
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
            return SaveUploadKey(intId, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SessionModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Digits)]
            public string Id { get; set; } = "";
            public string EntityType { get; set; }
            public string FileDescription { get; set; }
            public string FileName { get; set; }
            public bool IsPublic { get; set; }
            public string Key { get; set; }
        }
    }
}