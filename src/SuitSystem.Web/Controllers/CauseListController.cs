using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    public class CauseListController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CauseListController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new ListCauseLists.Request(id)).Result,
                    "list all items in cause list with cause list control number " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [CauseListUpdateTracker(Order = 100)]
        public JsonResult Update(UpdateCauseList.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "update changes to cases on cause list"));
        }
    }
}