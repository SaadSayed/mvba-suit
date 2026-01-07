using System;
using System.Web.Mvc;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class TractUpdateTrackerAttribute : ActionFilterAttribute
    {
        private readonly DomainEntityOperation _operation;
        private int _id;
        private TractUpdateTrackerModel _tractUpdateTrackerModel;

        public TractUpdateTrackerAttribute(string operation)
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
                var savedModel = (AngularResponseModel<SuitCaseTractModel3>)result.Data;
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

            alert = IoCUtility.GetInstance<ITractEventsUpdateHandler>().AfterAction(_id, _tractUpdateTrackerModel, _operation);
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

            _tractUpdateTrackerModel = IoCUtility.GetInstance<ITractEventsUpdateHandler>().BeforeAction(_id, _operation);
        }
    }
}