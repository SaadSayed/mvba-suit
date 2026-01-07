using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class PostedJudgmentReversedInSettingEvent : NotificationHandler<CreateSettingTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PostedJudgmentReversedInSettingEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Execute(SettingCase settingCase, User user, DateTime currentDate)
        {
            var settingEvent = new SettingEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SettingEventType.JudgmentReversed,
                ReferenceId = settingCase.Case.Id,
                Details = settingCase.Case.GetCaseNumber(),
                Document = DocumentType.None,
                Setting = settingCase.Setting
            };
            settingCase.Setting.SettingHistory.Add(settingEvent);
            _mediator.SaveToSqlServer(settingEvent);
        }

        private static bool ShouldExecuteEvent(SettingCase settingCase, SettingCaseModel settingCaseSnapShotBeforeAction)
        {
            return !settingCase.Case.HasJudgment && settingCaseSnapShotBeforeAction.HasJudgment;
        }

        protected override void Handle(CreateSettingTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.SettingCase, notification.SettingCaseSnapShotBeforeAction))
            {
                return;
            }

            Execute(notification.SettingCase, notification.User, notification.CurrentDate);
        }
    }
}