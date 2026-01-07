using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.Angular;
using SuitSystem.Web.Wrappers;

namespace SuitSystem.Web.Controllers
{
    public class UserAuthorizationController : MvbaControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UserAuthorizationController(
            IMediator mediator, 
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer(Order = 10)]
        [UserExistsInImpact(Order = 20)]
        public JsonResult Authorize()
        {
            return AsJson(TryCatch(() => _mediator.Send(new AuthorizeUserAngular.Request()).Result,
                    "authorize user"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult NotAuthorized()
        {
            return AsJson(TryCatch(() => _mediator.Send(new UserNotAuthorizedAngular.Request(new TempDataWrapper(TempData), new MvbaHttpContextWrapper(HttpContext))).Result,
                    "notify user they are not authorized"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult NotFound()
        {
            return AsJson(TryCatch(() => _mediator.Send(new UserNotFoundAngular.Request(new TempDataWrapper(TempData), new MvbaHttpContextWrapper(HttpContext))).Result,
                    "notify user the thing they were trying to access was not found"),
                JsonRequestBehavior.AllowGet);
        }
    }
}