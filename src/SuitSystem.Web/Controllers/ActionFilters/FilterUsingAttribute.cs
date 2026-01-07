using System;
using System.Linq;
using System.Web.Mvc;

using JetBrains.Annotations;

using log4net;

using MediatR;

using Microsoft.CSharp.RuntimeBinder;

using NHibernate;

using SuitSystem.Core;
using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class FilterUsingAttribute : ActionFilterAttribute
    {
        private const string Log = "log";
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly Type _filterType;
        private IActionFilter _actionFilter;

        public FilterUsingAttribute(Type filterType)
        {
            _filterType = filterType;
        }

        [CanBeNull]
        private static Alert TryGetAlert()
        {
            var mediator = IoCUtility.GetInstance<IMediator>();

            {
                var savedModel = mediator.TryGetEntryFromSession<SavedModelWithStringId>(CreateCaseFromSelectedPropertyAccountsAngular.UserMessage);
                if (!(savedModel is null))
                {
                    mediator.Send(new RemoveEntryFromSession.Request(CreateCaseFromSelectedPropertyAccountsAngular.UserMessage));
                    return savedModel.Alert;
                }
            }

            return null;
        }

        private void ApplyFilter(ControllerBase controller, ActionResult actionResult)
        {
            if (controller.TempData.TryGetValue("alert", out var tempData) && actionResult.GetType() == typeof(JsonResult))
            {
                dynamic result = ((JsonResult)actionResult).Data;
                if (result is IHaveMessage hasMessage)
                {
                    try
                    {
                        hasMessage.Message = new Message((Alert)tempData);
                    }
                    catch (RuntimeBinderException exception)
                    {
                        developerLogger.Error("Caught Exception in " + GetType().Name, exception);
                    }
                }
            }
            else if (actionResult.GetType() == typeof(ViewResult))
            {
                var alert = TryGetAlert();
                if (alert is null)
                {
                    return;
                }

                var viewResult = (ViewResult)actionResult;
                var viewDataDictionary = viewResult.ViewData;

                var haveAlert = (IHaveAlert)viewDataDictionary?.Model;
                if (haveAlert is null)
                {
                    return;
                }

                if (haveAlert.Alert is null)
                {
                    haveAlert.Alert = alert;
                }
            }
        }

        private IActionFilter GetActionFilter()
        {
            if (_filterType == typeof(LogActionFilter))
            {
                return IoCUtility.GetInstance<ILogActionFilter>();
            }

            throw new TypeMismatchException("Unknown filter type");
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var controller = filterContext.Controller;
            var actionResult = filterContext.Result;
            ApplyFilter(controller, actionResult);
            if (controller.TempData.Remove(Log))
            {
                return;
            }

            if (actionResult.GetType() == typeof(RedirectToRouteResult))
            {
                controller.TempData[Log] = Log;
            }

            var customAttributes = filterContext.ActionDescriptor.GetCustomAttributes(false);
            if (!customAttributes.Any(x => x is DoNotLog_LookupDataAttribute))
            {
                _actionFilter = GetActionFilter();
                _actionFilter?.OnActionExecuted(filterContext);
            }

            var alert = controller.TempData.TryGetValue("alert", out var tempData) ? (Alert)tempData : Alert.Empty();
            if (!(alert is null) && alert.IsError())
            {
                IoCUtility.GetInstance<IUnitOfWork>().Rollback();
            }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller.TempData.ContainsKey(Log))
            {
                return;
            }

            var customAttributes = filterContext.ActionDescriptor.GetCustomAttributes(false);
            if (!customAttributes.Any(x => x is DoNotLog_LookupDataAttribute))
            {
                _actionFilter = GetActionFilter();
                _actionFilter.OnActionExecuting(filterContext);
            }
        }
    }
}