using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Events;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions
{
    [UsedImplicitly]
    public class SettingEventsUpdateHandler : ISettingEventsUpdateHandler
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SettingEventsUpdateHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert AfterAction(IEnumerable<int> settingCaseIds, SettingUpdateTrackerModel settingUpdateTrackerModel, DomainEntityOperation operation)
        {
            var setting = _mediator.TryGetSetting(settingUpdateTrackerModel.Setting.Id); // force re-fetch so we have a consistent transaction
            if (setting is null)
            {
                return Alert.Empty();
            }

            var notification = Notification.Empty;
            if (operation == DomainEntityOperation.Delete)
            {
                settingUpdateTrackerModel.SettingEvents.ForEach(setting.SettingHistory.Add);
                settingUpdateTrackerModel.CaseEvents.ForEach(x =>
                {
                    var @case = _mediator.GetSuitCase(x.Case.Id); // force re-fetch so we have a consistent transaction

                    var saveMessage = _mediator.Send(new AddEventToCaseHistory.Request(@case, x)).Result;
                    if (!saveMessage.Item2.IsValid)
                    {
                        var message = $"Case {@case.GetCaseNumber()}: {saveMessage}";
                        // ReSharper disable once AccessToModifiedClosure
                        notification.Add(Notification.ErrorFor(message));
                    }
                });
                if (!notification.IsValid)
                {
                    return notification.ToAlert();
                }
            }
            else
            {
                var user = GetUser();
                var currentDate = GetCurrentDateTime();
                foreach (var settingCaseId in settingCaseIds)
                {
                    var settingCaseSnapShot = settingUpdateTrackerModel.SettingCaseModels.FirstOrDefault(x => x.Id == settingCaseId) ?? new SettingCaseModel();
                    var settingCase = TryGetSettingCase(settingCaseId);
                    AfterCaseSave(settingCase, settingCaseSnapShot, user, currentDate);
                }
            }

            try
            {
                var saveAlert = _mediator.SaveToSqlServer(setting);
                notification = saveAlert.ToNotification();
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            return notification.ToAlert();
        }

        public SettingUpdateTrackerModel BeforeAction(IEnumerable<int> settingCaseIds, int settingId, DomainEntityOperation operation)
        {
            Setting setting = null;
            if (settingId > 0)
            {
                setting = _mediator.TryGetSetting(settingId);
            }

            var settingCases = settingCaseIds.Select(TryGetSettingCase).Where(x => !(x is null)).ToList();
            if (setting is null)
            {
                setting = settingCases.FirstOrDefault()?.Setting;
            }

            var settingCaseUpdateTrackerModel = new SettingUpdateTrackerModel(setting, settingCases.Select(GetSettingCaseSnapShot).ToList());
            if (operation == DomainEntityOperation.Delete)
            {
                var currentDate = GetCurrentDateTime();
                var user = GetUser();
                foreach (var @case in settingCases)
                {
                    settingCaseUpdateTrackerModel.SettingEvents.Add(GetSettingEvent(@case, currentDate, user));
                    settingCaseUpdateTrackerModel.CaseEvents.Add(GetCaseEvent(@case, currentDate, user));
                }
            }

            return settingCaseUpdateTrackerModel;
        }

        private static SettingEvent GetSettingEvent(SettingCase settingCase, DateTime currentDate, User user)
        {
            return new SettingEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SettingEventType.CaseRemoved,
                ReferenceId = settingCase.Case.Id,
                Details = settingCase.Case.GetCaseNumber(),
                Document = DocumentType.None,
                Setting = settingCase.Setting
            };
        }

        private static CaseEvent GetCaseEvent(SettingCase settingCase, DateTime currentDate, User user)
        {
            return new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.RemovedFromSetting,
                ReferenceId = settingCase.Setting.Id,
                Details = settingCase.Setting.SearchName,
                Document = DocumentType.None,
                Case = settingCase.Case
            };
        }

        private void AfterCaseSave([CanBeNull] SettingCase settingCase, SettingCaseModel settingCaseSnapShot, User user, DateTime currentDate)
        {
            if (settingCase is null)
            {
                return;
            }

            _mediator.Publish(new CreateSettingTrackingEventRequest(settingCase, settingCaseSnapShot, user, currentDate)).Wait();
        }

        [CanBeNull]
        private SettingCase TryGetSettingCase(int id)
        {
            try
            {
                return _mediator.GetSettingCase(id);
            }
            catch (Exception exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                return null;
            }
        }

        private static SettingCaseModel GetSettingCaseSnapShot(SettingCase settingCase)
        {
            var @case = settingCase.Case;
            return new SettingCaseModel
            {
                Id = settingCase.Id,
                Withdrawn = settingCase.Withdrawn,
                HasJudgment = @case.HasJudgment,
                JudgmentType = @case.JudgmentType is null ? "" : @case.JudgmentType.Key
            };
        }

        private DateTime GetCurrentDateTime()
        {
            return _mediator.CurrentDateTime();
        }

        private User GetUser()
        {
            return _mediator.CurrentUser();
        }
    }
}