using System;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class RequiresAdminPermissionForAttribute : ActionFilterAttribute, IAmPermissionAttribute
    {
        private readonly string _actionAttempted;

        /// <summary>
        ///     verifies the user has permission to change lookup data (e.g. admin pages). Otherwise redirects to the home page.
        /// </summary>
        /// <param name="actionAttempted">
        ///     description that would complete the phrase 'you do not have permission to ...' e.g.
        ///     'edit common defendants'
        /// </param>
        public RequiresAdminPermissionForAttribute(string actionAttempted)
        {
            _actionAttempted = actionAttempted;
        }

        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentUser = mediator.CurrentUser();

            var permission = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenUserImpersonationPermission>(currentUser.LoginName);
            if (!(permission is null))
            {
                permission.IsAdmin = true;
                IoCUtility.GetInstance<IRavenDbSaveService>().Save(permission);
            }
            else
            {
                currentUser.IsAdmin = true;
            }

            if (!mediator.CurrentUserPermissions().IsAdmin)
            {
                throw new ArgumentException("setting IsAdmin failed");
            }
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            var mediator = IoCUtility.GetInstance<IMediator>();
            var currentUser = mediator.CurrentUser();

            var permission = IoCUtility.GetInstance<IRavenDbRepository>().Get<RavenUserImpersonationPermission>(currentUser.LoginName);
            if (!(permission is null))
            {
                permission.IsAdmin = false;
                IoCUtility.GetInstance<IRavenDbSaveService>().Save(permission);
            }
            else
            {
                currentUser.IsAdmin = false;
            }

            if (mediator.CurrentUserPermissions().IsAdmin)
            {
                throw new ArgumentException("unsetting IsAdmin failed");
            }
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.IsAdmin);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.IsAdmin)
            {
                var alert = Alert.Failure($"You do not have permission to {_actionAttempted}.");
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