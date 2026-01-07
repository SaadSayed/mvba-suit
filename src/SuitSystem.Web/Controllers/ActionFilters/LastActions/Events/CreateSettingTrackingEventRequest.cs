using System;
using System.Diagnostics;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    public sealed class CreateSettingTrackingEventRequest : INotification
    {
        [DebuggerStepThrough]
        public CreateSettingTrackingEventRequest(SettingCase settingCase, SettingCaseModel settingCaseSnapShotBeforeAction, User user, DateTime currentDate)
        {
            SettingCase = settingCase;
            SettingCaseSnapShotBeforeAction = settingCaseSnapShotBeforeAction;
            User = user;
            CurrentDate = currentDate;
        }

        public SettingCase SettingCase { get; }
        public SettingCaseModel SettingCaseSnapShotBeforeAction { get; }
        public User User { get; }
        public DateTime CurrentDate { get; }
    }
}