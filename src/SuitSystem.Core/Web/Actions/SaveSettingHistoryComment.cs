using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SaveSettingHistoryComment : RequestHandler<SaveSettingHistoryComment.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSettingHistoryComment(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert UpdateComment(SettingEvent settingEvent, string requestComment)
        {
            settingEvent.Details = requestComment;
            var alert = _mediator.SaveToSqlServer(settingEvent);
            if (!alert.IsSuccess())
            {
                return alert;
            }

            return alert.ToAlert("Comment was successfully updated.");
        }

        private Alert AddComment(Setting setting, string requestComment)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var settingEvent = new SettingEvent
            {
                Setting = setting,
                CreateDate = currentDateTime,
                CreatedBy = _mediator.CurrentUser(),
                Details = requestComment,
                Event = SettingEventType.Comment,
                EventDate = currentDateTime
            };
            _mediator.SaveToSqlServer(settingEvent);
            setting.SettingHistory.Add(settingEvent);
            var notification = _mediator.SaveToSqlServer(setting);

            return notification.ToAlert("Comment was successfully saved.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            if (!(request.Id is null))
            {
                var (settingEvent, _) = _mediator.TryGetSettingEventOrAlert(request.Id); // checked
                if (!(settingEvent is null))
                {
                    return UpdateComment(settingEvent, request.Comment);
                }
            }

            if (!(request.EntityId is null))
            {
                var (setting, _) = _mediator.TryGetSettingOrAlert(request.EntityId); // checked
                if (!(setting is null))
                {
                    return AddComment(setting, request.Comment);
                }
            }

            return Alert.Failure("Setting Id or Setting Event Id are required");

        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Setting))]
            public string EntityId { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(SettingEvent)), ValidationReplaceZeroValueWithNull]
            public string Id { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Comment { get; set; } = "";
        }
    }
}