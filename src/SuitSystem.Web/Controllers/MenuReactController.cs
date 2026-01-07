using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.Actions;

namespace SuitSystem.Web.Controllers
{
    public class MenuReactController : MvbaControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MenuReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ShowFooter()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetFooterReactModel.Request()).Result,
                    "get footer for user", updateUserLastAction: false),
                JsonRequestBehavior.AllowGet);
        }
    }
}