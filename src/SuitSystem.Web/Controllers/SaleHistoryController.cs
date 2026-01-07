using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SaleHistoryController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleHistoryController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new EditSaleHistory.Request(id)).Result,
                    "get history for sale " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeSaleCommentsWithRedirectOnError("delete comment in sale history", "request.Id", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteComment(DeleteSaleHistoryComment.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete comment " + request.Id + " from sale"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveComment(SaveSaleHistoryComment.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save/update comment " + request.Id + " on sale " + request.EntityId));
        }
    }
}