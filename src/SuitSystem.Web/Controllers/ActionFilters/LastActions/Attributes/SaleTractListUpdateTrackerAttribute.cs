using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class SaleTractListUpdateTrackerAttribute : ActionFilterAttribute
    {
        private DomainEntityOperation _operation;
        private List<int> _saleTractIds;
        private SaleTractUpdateTrackerModel _saleTractUpdateTrackerModel;

        public SaleTractListUpdateTrackerAttribute(string operation)
        {
            _operation = DomainEntityOperation.GetFor(operation);
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var alert = (Alert)filterContext.Controller.TempData["alert"];
            if (!(alert is null) && alert.IsError())
            {
                return;
            }

            alert = IoCUtility.GetInstance<ISaleTractListEventsUpdateHandler>().AfterAction(_saleTractIds, _saleTractUpdateTrackerModel, _operation);
            if (alert.IsError())
            {
                filterContext.Controller.TempData["alert"] = alert;
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var value = filterContext.ActionParameters.FirstOrDefault().Value;
            if (value is IHaveSaleTractAfterActionFieldsWithReason removeRequest)
            {
                if (ReasonToRemoveTractFromSale.GetFor(removeRequest.Reason) == ReasonToRemoveTractFromSale.Withdrawn)
                {
                    _operation = DomainEntityOperation.Save;
                }
            }

            var addRequest = (IHaveSaleTractAfterActionFields)value;
            _saleTractIds = addRequest.ItemIds.Select(x=>x.ToInt32()).ToList();
            _saleTractUpdateTrackerModel = IoCUtility.GetInstance<ISaleTractListEventsUpdateHandler>().BeforeAction(addRequest.Id.ToInt32(), _saleTractIds, _operation);
        }
    }
}