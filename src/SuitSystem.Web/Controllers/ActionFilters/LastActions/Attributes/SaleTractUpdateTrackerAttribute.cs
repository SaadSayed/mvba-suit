using System.Linq;
using System.Web.Mvc;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Models;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes
{
    public class SaleTractUpdateTrackerAttribute : ActionFilterAttribute
    {
        private DomainEntityOperation _operation;
        private int _saleTractId;
        [CanBeNull]
        private SaleTractUpdateTrackerModel _saleTractUpdateTrackerModel;

        public SaleTractUpdateTrackerAttribute(string operation)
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

            if (!(_saleTractUpdateTrackerModel is null))
            {
                alert = IoCUtility.GetInstance<ISaleTractEventsUpdateHandler>().AfterAction(_saleTractId, _saleTractUpdateTrackerModel, _operation);
                if (alert.IsError())
                {
                    filterContext.Controller.TempData["alert"] = alert;
                }
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (_operation == DomainEntityOperation.Save)
            {
                _saleTractId = filterContext.GetIntId();
            }
            else if (_operation == DomainEntityOperation.Delete || _operation == DomainEntityOperation.Reactivate)
            {
                _saleTractId = filterContext.GetIntId();
                var value = filterContext.ActionParameters.FirstOrDefault().Value;
                if (value is DeleteModelWithIntId model)
                {
                    if (ReasonToRemoveTractFromSale.GetFor(model.Reason) == ReasonToRemoveTractFromSale.Withdrawn)
                    {
                        _operation = DomainEntityOperation.Save;
                    }
                }
                else if (value is RemoveSaleTractAngular.Request request)
                {
                    if (ReasonToRemoveTractFromSale.GetFor(request.Reason) == ReasonToRemoveTractFromSale.Withdrawn)
                    {
                        _operation = DomainEntityOperation.Save;
                    }
                }
                
            }

            if (_saleTractId > 0)
            {
                var saleTract = IoCUtility.GetInstance<IMediator>().TryGetSaleTract(_saleTractId);
                if (!(saleTract is null))
                {
                    _saleTractUpdateTrackerModel = IoCUtility.GetInstance<ISaleTractEventsUpdateHandler>().BeforeAction(_saleTractId, saleTract.Sale.Id, _operation);
                }
            }
        }
    }
}