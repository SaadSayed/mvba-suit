using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class CaseWithdrawnFromSettingEvent : NotificationHandler<CreateSettingTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseWithdrawnFromSettingEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Execute(SettingCase settingCase, User user, DateTime currentDate)
        {
            var @case = settingCase.Case;
            var setting = settingCase.Setting;

            var settingEvent = new SettingEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SettingEventType.CaseWithdrawn,
                ReferenceId = @case.Id,
                Details = @case.GetCaseNumber(),
                Document = DocumentType.None,
                Setting = setting
            };
            setting.SettingHistory.Add(settingEvent);
            _mediator.SaveToSqlServer(settingEvent);

            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.WithdrawnFromSetting,
                ReferenceId = setting.Id,
                Details = setting.SearchName,
                Document = DocumentType.None,
                Case = settingCase.Case
            };

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static bool ShouldExecuteEvent(SettingCase settingCase, SettingCaseModel settingCaseSnapShotBeforeAction)
        {
            return settingCase.Withdrawn && !settingCaseSnapShotBeforeAction.Withdrawn && settingCaseSnapShotBeforeAction.Id > 0;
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