using System;
using System.Web.Mvc;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class TractPropertyAccountUpdateTrackerAttribute : ActionFilterAttribute
    {
        private readonly DomainEntityOperation _operation;
        private int _id;
        private TractPropertyAccountUpdateTrackerModel _tractPropertyAccountUpdateTrackerModel;

        public TractPropertyAccountUpdateTrackerAttribute(string operation)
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

            var result = (JsonResult)filterContext.Result;
            if (_operation == DomainEntityOperation.Save)
            {
                var savedModel = (AngularResponseModel<BankruptcyPropertyAccountAngularModel>)result.Data;
                if (savedModel.Alert.IsError())
                {
                    return;
                }

                // ReSharper disable once PossibleNullReferenceException
                var routeValue = savedModel.Item.Id.ToInt32();
                _id = routeValue;
            }
            else
            {
                if (((Alert)result.Data).IsError())
                {
                    return;
                }
            }

            alert = IoCUtility.GetInstance<ITractPropertyAccountEventsUpdateHandler>().AfterAction(_id, _tractPropertyAccountUpdateTrackerModel, _operation);
            if (alert.IsError())
            {
                filterContext.Controller.TempData["alert"] = alert;
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (_operation == DomainEntityOperation.Delete || _operation == DomainEntityOperation.Reactivate)
            {
                _id = filterContext.GetIntId();
            }
            else
            {
                _id = 0;
            }

            _tractPropertyAccountUpdateTrackerModel = IoCUtility.GetInstance<ITractPropertyAccountEventsUpdateHandler>().BeforeAction(_id, _operation);
        }
    }
}