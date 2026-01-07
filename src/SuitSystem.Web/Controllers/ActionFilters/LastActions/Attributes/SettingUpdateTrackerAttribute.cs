using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class SettingUpdateTrackerAttribute : ActionFilterAttribute
    {
        private List<CaseUpdateTrackerModel> _caseUpdateTrackerModels;
        private DomainEntityOperation _operation;
        private List<int> _settingCaseIds;
        private SettingUpdateTrackerModel _settingUpdateTrackerModel;

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var alert = (Alert)filterContext.Controller.TempData["alert"];
            if (!(alert is null) && alert.IsError())
            {
                return;
            }

            alert = IoCUtility.GetInstance<ISettingEventsUpdateHandler>().AfterAction(_settingCaseIds, _settingUpdateTrackerModel, _operation);
            if (alert.IsError())
            {
                filterContext.Controller.TempData["alert"] = alert;
            }

            if (_operation == DomainEntityOperation.Save)
            {
                var caseEventsUpdateHandler = IoCUtility.GetInstance<ICaseEventsUpdateHandler>();
                var alerts = new List<Alert>();
                foreach (var caseUpdateTrackerModel in _caseUpdateTrackerModels)
                {
                    var afterActionMessage = caseEventsUpdateHandler.AfterAction(caseUpdateTrackerModel.CaseSnapShot.Id, caseUpdateTrackerModel, _operation);
                    if (afterActionMessage.IsError())
                    {
                        alerts.Add(afterActionMessage);
                    }
                }

                if (alerts.Any())
                {
                    var newMessage = alerts.Select(x => x.Text).Join(" ");
                    filterContext.Controller.TempData["alert"] = Alert.Failure(newMessage);
                }
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var value = filterContext.ActionParameters.FirstOrDefault().Value;
            var model = (IHaveSettingAfterActionFields)value;
            _operation = value is IHaveSettingAfterActionFieldsWithReason value2 && ReasonToRemoveCaseFromSetting.GetFor(value2.ReasonToRemoveCaseFromSetting) == ReasonToRemoveCaseFromSetting.Delete
                ? DomainEntityOperation.Delete
                : DomainEntityOperation.Save;
            _settingCaseIds = model.SettingCases.Select(x => x.Id).ToList();
            _settingUpdateTrackerModel = IoCUtility.GetInstance<ISettingEventsUpdateHandler>().BeforeAction(_settingCaseIds, model.Id.ToInt32(), _operation);
            var caseUpdateTrackerModels = new List<CaseUpdateTrackerModel>();
            if (_operation == DomainEntityOperation.Save)
            {
                var mediator = IoCUtility.GetInstance<IMediator>();
                var caseEventsUpdateHandler = IoCUtility.GetInstance<ICaseEventsUpdateHandler>();
                foreach (var settingCaseId in _settingCaseIds)
                {
                    var settingCase = mediator.GetSettingCase(settingCaseId);
                    caseUpdateTrackerModels.Add(caseEventsUpdateHandler.BeforeAction(settingCase.Case.Id, _operation));
                }

                _caseUpdateTrackerModels = caseUpdateTrackerModels;
            }
        }
    }
}