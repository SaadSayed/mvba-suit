using System;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    /// <summary>
    ///     verifies the user has permission.
    /// </summary>
    public class RequiresPermissionToManageDataloadsAttribute : ActionFilterAttribute, IAmPermissionAttribute
    {
        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.CurrentUser().CanManageDataloads = true;
            if (!mediator.CurrentUserPermissions().ToManageDataloads)
            {
                throw new ArgumentException("setting CanManageDataloads failed");
            }
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.CurrentUser().CanManageDataloads = false;
            if (mediator.CurrentUserPermissions().ToManageDataloads)
            {
                throw new ArgumentException("unsetting CanManageDataloads failed");
            }
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToManageDataloads);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.ToManageDataloads)
            {
                var alert = Alert.Failure("You do not have permission to manage dataloads.");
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