using System;
using System.Web.Mvc;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class BankruptcyPropertyAccountUpdateTrackerAttribute : ActionFilterAttribute
    {
        private readonly DomainEntityOperation _operation;
        private BankruptcyPropertyAccountUpdateTrackerModel _bankruptcyPropertyAccountUpdateTrackerModel;
        private int _id;

        public BankruptcyPropertyAccountUpdateTrackerAttribute(string operation)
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
                if (result.Data is AngularResponseModel<BankruptcyPropertyAccountAngularModel> angularResponseModel)
                {
                    if (angularResponseModel.Alert.IsError())
                    {
                        return;
                    }

                    // ReSharper disable once PossibleNullReferenceException
                    var routeValue = angularResponseModel.Item.Id.ToInt32();
                    _id = routeValue;
                }
                else if (result.Data is ReactResponseModel<BankruptcyPropertyAccountReactModel> reactResponseModel)
                {
                    if (reactResponseModel.Alert.IsError())
                    {
                        return;
                    }

                    // ReSharper disable once PossibleNullReferenceException
                    var routeValue = reactResponseModel.Item.Id.ToInt32();
                    _id = routeValue;
                }
                else
                {
                    var routeValue = result.Data.ToInt32(); // if this throws, add new else if above
                    _id = routeValue;
                }
            }
            else
            {
                if (((Alert)result.Data).IsError())
                {
                    return;
                }
            }

            alert = IoCUtility.GetInstance<IBankruptcyPropertyAccountEventsUpdateHandler>().AfterAction(_id, _bankruptcyPropertyAccountUpdateTrackerModel, _operation);
            if (alert.IsError())
            {
                filterContext.Controller.TempData["alert"] = alert;
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (_operation == DomainEntityOperation.Delete || _operation == DomainEntityOperation.Reactivate || _operation == DomainEntityOperation.Deactivate)
            {
                _id = filterContext.GetIntId();
            }
            else
            {
                _id = 0;
            }

            _bankruptcyPropertyAccountUpdateTrackerModel = IoCUtility.GetInstance<IBankruptcyPropertyAccountEventsUpdateHandler>().BeforeAction(_id, _operation);
        }
    }
}