using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Extensions;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class RequiresPermissionToChangeBankruptcyComments : ActionFilterAttribute, IAmPermissionAttribute
    {
        private readonly string _actionAttempted;
        public readonly string PathToBankruptcyCaseEventId;

        /// <summary>
        ///     verifies the user has permission to edit bankruptcy comments. Otherwise, redirects to the case page if an
        ///     appropriate objectPath is given, otherwise redirects to the bankruptcy case list page.
        /// </summary>
        /// <param name="actionAttempted">
        ///     description that would complete the phrase 'you do not have permission to ...' e.g. 'add
        ///     tracts'
        /// </param>
        /// <param name="pathToBankruptcyCaseEventId"> e.g. 'model.Id' or 'id', use null if the bankruptcy case id is unavailable </param>
        public RequiresPermissionToChangeBankruptcyComments(string actionAttempted, string pathToBankruptcyCaseEventId)
        {
            _actionAttempted = actionAttempted;
            PathToBankruptcyCaseEventId = pathToBankruptcyCaseEventId;
        }

        public void GrantPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeOtherUserComments = true;
#pragma warning restore CS0618
        }

        public void DenyPermissionToCurrentUser()
        {
#pragma warning disable CS0618
            IoCUtility.GetInstance<IMediator>().CurrentUser().CanChangeOtherUserComments = false;
#pragma warning restore CS0618
        }

        public string GetPermissionNameForJavaScript()
        {
            return nameof(PermissionModel.ToChangeOthersComments);
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            var id = 0;
            if (!string.IsNullOrEmpty(PathToBankruptcyCaseEventId))
            {
                id = filterContext.GetIntId(PathToBankruptcyCaseEventId);
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyCaseEvent = mediator.TryGetBankruptcyCaseEvent(id); // id could be for bankruptcy case when creating
            if (!(bankruptcyCaseEvent is null) && !mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(bankruptcyCaseEvent.CreatedBy)).Result)
            {
                var alert = Alert.Failure($"You do not have permission to {_actionAttempted}.");
                filterContext.Controller.TempData["alert"] = alert;
                filterContext.Result = new JsonResult
                {
                    Data = alert,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }

            var hasPermission = mediator.CurrentUserPermissions();
            if (!hasPermission.ToChangeOthersComments)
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