using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class RequiresPermissionToChangeBankruptciesWithRedirectOnError : ActionFilterAttribute, IAmPermissionAttribute
    {
        private readonly string _actionAttempted;

        /// <summary>
        ///     verifies the user has permission to edit bankruptcies. Otherwise, redirects to the case page if an appropriate
        ///     objectPath is given, otherwise redirects to the bankruptcy case list page.
        /// </summary>
        /// <param name="actionAttempted">
        ///     description that would complete the phrase 'you do not have permission to ...' e.g. 'add
        ///     tracts'
        /// </param>
        public RequiresPermissionToChangeBankruptciesWithRedirectOnError(string actionAttempted)
        {
            _actionAttempted = actionAttempted;
        }

        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeBankruptcies = true;
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeBankruptcies = false;
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToChangeBankruptcies);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!(hasPermission.IsAdmin || hasPermission.ToChangeBankruptcies))
            {
                filterContext.Controller.TempData["alert"] = Alert.Failure($"You do not have permission to {_actionAttempted}.");
                filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotAuthorized());
            }
        }
    }
}