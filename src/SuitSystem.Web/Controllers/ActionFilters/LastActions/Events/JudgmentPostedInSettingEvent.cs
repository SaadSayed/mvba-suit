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
    public sealed class JudgmentPostedInSettingEvent : NotificationHandler<CreateSettingTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public JudgmentPostedInSettingEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Execute(SettingCase settingCase, User user, DateTime currentDate)
        {
            var settingEvent = new SettingEvent
            {
                CreateDate = currentDate,
                // ReSharper disable once PossibleInvalidOperationException
                EventDate = settingCase.Case.JudgmentDate.Value,
                CreatedBy = user,
                Event = SettingEventType.JudgmentPosted,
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
            return settingCase.Case.HasJudgment && !settingCaseSnapShotBeforeAction.HasJudgment && !(settingCase.Case.JudgmentType is null);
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