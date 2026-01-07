using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class RequiresPermissionToRequestMassMailForAttribute : ActionFilterAttribute, IAmPermissionAttribute
    {
        private readonly string _actionAttempted;

        /// <summary>
        ///     verifies the user has permission to request mass mail. Otherwise, redirects to the home page.
        /// </summary>
        /// <param name="actionAttempted">
        ///     description that would complete the phrase 'you do not have permission to ...' e.g.
        ///     'edit common defendants'
        /// </param>
        public RequiresPermissionToRequestMassMailForAttribute(string actionAttempted)
        {
            _actionAttempted = actionAttempted;
        }

        public void GrantPermissionToCurrentUser()
        {
            var instance = IoCUtility.GetInstance<IMediator>();
            var currentUser = instance.CurrentUser();
#pragma warning disable CS0618
            currentUser.CanRequestMassMail = true;
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanRequestMassMail = false;
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToRequestMassMail);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.ToRequestMassMail)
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