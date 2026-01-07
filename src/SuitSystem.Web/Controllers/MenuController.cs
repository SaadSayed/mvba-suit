using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.Angular;
using SuitSystem.Web.Controllers.Actions;

namespace SuitSystem.Web.Controllers
{
    public class MenuController : MvbaControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MenuController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer(Order = 10)]
        [UserExistsInImpact(Order = 20)]
        public JsonResult ShowMenu()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetMenuModel.Request()).Result,
                    "get menu items for user", updateUserLastAction:false),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ShowFooter()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetFooterAngularModel.Request()).Result,
                    "get footer for user", updateUserLastAction: false),
                JsonRequestBehavior.AllowGet);
        }
    }
}