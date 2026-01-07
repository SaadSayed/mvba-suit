using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteSettingHistoryComment : RequestHandler<DeleteSettingHistoryComment.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSettingHistoryComment(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(SettingEvent settingEvent)
        {
            if (!_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(settingEvent.CreatedBy)).Result)
            {
                return Alert.Failure("You cannot delete other users' comments.");
            }

            if (settingEvent.Details is null)
            {
                return Alert.Failure("This is not a comment.");
            }

            var notification = _saveService.Delete<SettingEvent>(settingEvent.Id);
            return notification.ToAlert("Comment was successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var settingEvent = _mediator.GetSettingEvent(request.Id); // checked

            return Delete(settingEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(SettingEvent))]
            public string Id { get; set; } = "";
        }
    }
}