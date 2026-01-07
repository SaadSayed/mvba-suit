using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    /// <summary>
    ///     verifies the user has permission to save TEA data. Otherwise, redirects to the tea search page.
    /// </summary>
    public class RequiresPermissionToChangeTeaDataWithRedirectOnError : ActionFilterAttribute, IAmPermissionAttribute
    {
        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeTEAData = true;
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeTEAData = false;
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToSaveTeaData);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.ToSaveTeaData)
            {
                filterContext.Controller.TempData["alert"] = Alert.Failure("You do not have permission to change TEA data.");
                filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotAuthorized());
            }
        }
    }
}