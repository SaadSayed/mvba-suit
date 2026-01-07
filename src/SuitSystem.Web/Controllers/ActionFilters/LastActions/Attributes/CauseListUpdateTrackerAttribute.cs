using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class CauseListUpdateTrackerAttribute : ActionFilterAttribute
    {
        private List<CaseUpdateTrackerModel> _caseUpdateTrackerModels;

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var alert = (Alert)filterContext.Controller.TempData["alert"];
            if (!(alert is null) && alert.IsError())
            {
                return;
            }

            var caseEventsUpdateHandler = IoCUtility.GetInstance<ICaseEventsUpdateHandler>();
            var alerts = _caseUpdateTrackerModels
                .Select(x => caseEventsUpdateHandler.AfterAction(x.CaseSnapShot.Id, x, DomainEntityOperation.Save))
                .Where(x => x.IsError()).ToList();
            if (alerts.Any())
            {
                filterContext.Controller.TempData["alert"] = Alert.Failure(alerts.Select(x => x.Text).Join(" "));
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var value = filterContext.ActionParameters.FirstOrDefault().Value;
            var model = (IHaveCauseListAfterActionFields)value;
            var caseIds = model.Items.Select(x => x.Id);
            _caseUpdateTrackerModels = new List<CaseUpdateTrackerModel>();
            var caseEventsUpdateHandler = IoCUtility.GetInstance<ICaseEventsUpdateHandler>();
            foreach (var caseId in caseIds)
            {
                var @case = IoCUtility.GetInstance<IMediator>().GetSuitCase(caseId);
                _caseUpdateTrackerModels.Add(caseEventsUpdateHandler.BeforeAction(@case.Id, DomainEntityOperation.Save));
            }
        }
    }
}