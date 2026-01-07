using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.Angular;

namespace SuitSystem.Web.Controllers
{
    public class HomeController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public HomeController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer(Order = 10)]
        [UserExistsInImpact(Order = 20)]
        public JsonResult Index()
        {
            return Json(TryCatch(() => _mediator.Send(new GetMvbaHomeModel.Request()).Result,
                    "home page"),
                JsonRequestBehavior.AllowGet);
        }
    }
}