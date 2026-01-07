using System;
using System.Web.Mvc;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class BankruptcyTractUpdateTrackerAttribute : ActionFilterAttribute
    {
        private readonly DomainEntityOperation _operation;
        private BankruptcyTractUpdateTrackerModel _bankruptcyTractUpdateTrackerModel;
        private int _id;

        public BankruptcyTractUpdateTrackerAttribute(string operation)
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
                if (result.Data is AngularResponseModel<BankruptcyTractAngularModel> angularSavedModel)
                {
                    if (angularSavedModel.Alert.IsError() || angularSavedModel.Item is null)
                    {
                        return;
                    }
                    var routeValue = angularSavedModel.Item.Id.ToInt32();
                    _id = routeValue;
                }
                else if (result.Data is ReactResponseModel<BankruptcyTractReactModel> reactResponseModel)
                {
                    if (reactResponseModel.Alert.IsError() || reactResponseModel.Item is null)
                    {
                        return;
                    }
                    var routeValue = reactResponseModel.Item.Id.ToInt32();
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

            alert = IoCUtility.GetInstance<IBankruptcyTractEventsUpdateHandler>().AfterAction(_id, _bankruptcyTractUpdateTrackerModel, _operation);
            if (alert.IsError())
            {
                filterContext.Controller.TempData["alert"] = alert;
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (_operation == DomainEntityOperation.Delete || _operation == DomainEntityOperation.Deactivate || _operation == DomainEntityOperation.Reactivate)
            {
                _id = filterContext.GetIntId();
            }
            else
            {
                _id = 0;
            }

            _bankruptcyTractUpdateTrackerModel = IoCUtility.GetInstance<IBankruptcyTractEventsUpdateHandler>().BeforeAction(_id, _operation);
        }
    }
}