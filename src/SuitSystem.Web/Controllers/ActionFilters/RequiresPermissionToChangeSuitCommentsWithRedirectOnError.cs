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
    public class RequiresPermissionToChangeSuitCommentsWithRedirectOnError : ActionFilterAttribute, IAmPermissionAttribute
    {
        private readonly string _actionAttempted;
        public readonly string PathToSuitCaseEventId;

        /// <summary>
        ///     verifies the user has permission to edit suit comments. Otherwise, redirects to the case page if an appropriate
        ///     objectPath is given, otherwise redirects to the bankruptcy case list page.
        /// </summary>
        /// <param name="actionAttempted">
        ///     description that would complete the phrase 'you do not have permission to ...' e.g. 'add
        ///     tracts'
        /// </param>
        /// <param name="pathToSuitCaseEventId"> e.g. 'model.Id' or 'id', use null if the bankruptcy case id is unavailable </param>
        public RequiresPermissionToChangeSuitCommentsWithRedirectOnError(string actionAttempted, string pathToSuitCaseEventId)
        {
            _actionAttempted = actionAttempted;
            PathToSuitCaseEventId = pathToSuitCaseEventId;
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
            if (!string.IsNullOrEmpty(PathToSuitCaseEventId))
            {
                id = filterContext.GetIntId(PathToSuitCaseEventId);
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var caseEvent = mediator.TryGetCaseEvent(id);
            if (!(caseEvent is null) && !mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(caseEvent.CreatedBy)).Result)
            {
                filterContext.Controller.TempData["alert"] = Alert.Failure($"You do not have permission to {_actionAttempted}.");
                filterContext.Result = Redirect.To((UserAuthorizationController c) => c.NotAuthorized());
            }
        }
    }
}