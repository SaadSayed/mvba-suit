using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Web.Controllers.ActionFilters
{
    public class AddPermissionInfoToTheMapAttribute : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            if (filterContext.Result is ViewResult viewResult)
            {
                var result = viewResult;
                if (result.ViewData.Model is IUserPermissionsMap data)
                {
                    var mediator = IoCUtility.GetInstance<IMediator>();
                    data.Permission = mediator.CurrentUserPermissions();
                }
            }

            base.OnResultExecuting(filterContext);
        }
    }
}