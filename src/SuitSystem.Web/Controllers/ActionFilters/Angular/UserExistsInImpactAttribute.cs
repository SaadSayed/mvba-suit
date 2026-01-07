using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters.Angular
{
    public class UserExistsInImpactAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var user = mediator.CurrentUser();
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (user is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                filterContext.Controller.TempData["alert"] = Alert.Failure("You are not a registered iMPACT user. You do not have permission to access the application.");
                filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotAuthorized());
            }
            // ReSharper restore HeuristicUnreachableCode
        }
    }
}