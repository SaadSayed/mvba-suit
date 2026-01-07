using System.Linq;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class CaseUpdateTrackerAttribute : ActionFilterAttribute
    {
        private readonly DomainEntityOperation _operation;
        private int _caseId;
        private CaseUpdateTrackerModel _caseUpdateTrackerModel;

        public CaseUpdateTrackerAttribute(string operation)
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

            if (filterContext.Result is RedirectToRouteResult routeResult && _operation != DomainEntityOperation.Delete)
            {
                var routeValue = (string)routeResult.RouteValues["id"];
                _caseId = int.Parse(routeValue);
            }

            {
                if (filterContext.Result is JsonResult filterContextResult && _operation == DomainEntityOperation.CreateFromBatch)
                {
                    var savedModel = (SuitCaseEditModel)filterContextResult.Data;
                    if (savedModel.Alert.IsSuccess())
                    {
                        // ReSharper disable once PossibleNullReferenceException
                        _caseId = IoCUtility.GetInstance<IMediator>().GetSuitCase(savedModel.Id).Id;
                    }
                }
            }

            {
                if (filterContext.Result is JsonResult filterContextResult && (_operation == DomainEntityOperation.Save || _operation == DomainEntityOperation.Update))
                {
                    var savedModel = (AngularResponseModel<SuitCaseEditModel>)filterContextResult.Data;
                    if (savedModel.Alert.IsSuccess())
                    {
                        // ReSharper disable once PossibleNullReferenceException
                        _caseId = IoCUtility.GetInstance<IMediator>().GetSuitCase(savedModel.Item.Id).Id;
                    }
                }
            }

            alert = IoCUtility.GetInstance<ICaseEventsUpdateHandler>().AfterAction(_caseId, _caseUpdateTrackerModel, _operation);
            if (alert.IsError())
            {
                filterContext.Controller.TempData["alert"] = alert;
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var sendLastAction = true;

            if (_operation == DomainEntityOperation.Delete)
            {
                _caseId = filterContext.GetIntIdForCase();
                if (filterContext.ActionParameters.FirstOrDefault().Value is DeleteCaseModel deleteCaseModel)
                {
                    sendLastAction = deleteCaseModel.SendLastAction;
                }
            }
            else if (_operation == DomainEntityOperation.CreateFromBatch || _operation == DomainEntityOperation.Save)
            {
                _caseId = 0;
            }
            else
            {
                _caseId = filterContext.GetIntIdForCase();
            }

            _caseUpdateTrackerModel = !sendLastAction
                ? IoCUtility.GetInstance<ICaseEventsUpdateHandler>().BeforeAction(_caseId, _operation, false)
                : IoCUtility.GetInstance<ICaseEventsUpdateHandler>().BeforeAction(_caseId, _operation);
        }
    }
}