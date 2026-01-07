using System;
using System.Linq;
using System.Web.Mvc;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class BankruptcyCaseUpdateTrackerAttribute : ActionFilterAttribute
    {
        private readonly DomainEntityOperation _operation;
        private int _bankruptcyCaseId;
        private BankruptcyCaseUpdateTrackerModel _bankruptcyCaseUpdateTrackerModel;

        public BankruptcyCaseUpdateTrackerAttribute(string operation)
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
                if (result.Data is AngularResponseModel<BankruptcyCaseViewModel> angularResponseModel)
                {
                    if (angularResponseModel.Alert.IsError())
                    {
                        return;
                    }
                    if (!(angularResponseModel.Item?.Id is null))
                    {
                        _bankruptcyCaseId = angularResponseModel.Item.Id.ToInt32();
                    }
                }
                else if (result.Data is ReactResponseModel<BankruptcyCaseReactModel> reactResponseModel)
                {
                    if (reactResponseModel.Alert.IsError())
                    {
                        return;
                    }
                    if (!(reactResponseModel.Item?.Id is null))
                    {
                        _bankruptcyCaseId = reactResponseModel.Item.Id.ToInt32();
                    }
                }

            }

            alert = IoCUtility.GetInstance<IBankruptcyCaseEventsUpdateHandler>().AfterAction(_bankruptcyCaseId, _bankruptcyCaseUpdateTrackerModel, _operation);
            if (alert.IsError())
            {
                filterContext.Controller.TempData["alert"] = alert;
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (_operation == DomainEntityOperation.Delete)
            {
                var bankruptcyCaseId = filterContext.ActionParameters.FirstOrDefault().Value;
                _bankruptcyCaseId = bankruptcyCaseId.ToInt32();
            }
            else
            {
                _bankruptcyCaseId = filterContext.GetIntId();
            }

            _bankruptcyCaseUpdateTrackerModel = IoCUtility.GetInstance<IBankruptcyCaseEventsUpdateHandler>().BeforeAction(_bankruptcyCaseId, _operation);
        }
    }
}