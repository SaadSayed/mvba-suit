using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    /// <summary>
    ///     verifies the user has permission to delete uploaded files.
    /// </summary>
    public class RequiresPermissionToDeleteUploadedFilesAttribute : ActionFilterAttribute, IAmPermissionAttribute
    {
        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanDeleteFile = true;
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanDeleteFile = false;
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToDeleteUploadedFiles);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.ToDeleteUploadedFiles)
            {
                var alert = Alert.Failure("You do not have permission to delete uploaded files.");
                filterContext.Controller.TempData["alert"] = alert;
                filterContext.Result = new JsonResult
                {
                    Data = alert,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
        }
    }
}