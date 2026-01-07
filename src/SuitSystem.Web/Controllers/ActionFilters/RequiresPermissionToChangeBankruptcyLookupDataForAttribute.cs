using System;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class RequiresPermissionToChangeBankruptcyLookupDataForAttribute : ActionFilterAttribute, IAmPermissionAttribute
    {
        private readonly string _actionAttempted;

        /// <summary>
        ///     verifies the user has permission to change bankruptcy lookup data (e.g. admin pages). Otherwise redirects to the home page.
        /// </summary>
        /// <param name="actionAttempted">
        ///     description that would complete the phrase 'you do not have permission to ...' e.g.
        ///     'edit common defendants'
        /// </param>
        public RequiresPermissionToChangeBankruptcyLookupDataForAttribute(string actionAttempted)
        {
            _actionAttempted = actionAttempted;
        }

        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.CurrentUser().CanChangeBankruptcyLookupData = true;
            if (!mediator.CurrentUserPermissions().ToChangeBankruptcyLookupData)
            {
                throw new ArgumentException("setting CanChangeBankruptcyLookupData failed");
            }
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            var mediator = IoCUtility.GetInstance<IMediator>();
            mediator.CurrentUser().CanChangeBankruptcyLookupData = false;
            if (mediator.CurrentUserPermissions().ToChangeBankruptcyLookupData)
            {
                throw new ArgumentException("unsetting ToChangeBankruptcyLookupData failed");
            }
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToChangeBankruptcyLookupData);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var mediator = IoCUtility.GetInstance<IMediator>();

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.ToChangeBankruptcyLookupData)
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