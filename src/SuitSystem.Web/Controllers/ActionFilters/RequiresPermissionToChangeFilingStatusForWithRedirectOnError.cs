using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class RequiresPermissionToChangeFilingStatusForWithRedirectOnError : ActionFilterAttribute, IAmPermissionAttribute
    {
        private readonly string _actionAttempted;

        /// <summary>
        ///     verifies the user has permission to change filing status. Otherwise, redirects to the home page.
        /// </summary>
        /// <param name="actionAttempted">
        ///     description that would complete the phrase 'you do not have permission to ...' e.g.
        ///     'Change filing status to Rejected'
        /// </param>
        public RequiresPermissionToChangeFilingStatusForWithRedirectOnError(string actionAttempted)
        {
            _actionAttempted = actionAttempted;
        }

        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeFilingStatus = true;
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeFilingStatus = false;
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToChangeFilingStatus);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.ToChangeFilingStatus)
            {
                filterContext.Controller.TempData["alert"] = Alert.Failure($"You do not have permission to {_actionAttempted}.");
                filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotAuthorized());
            }
        }
    }
}