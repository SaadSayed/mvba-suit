using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class CaseHistoryController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseHistoryController(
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
            return Json(TryCatch(() => _mediator.Send(new GetCaseHistoryAngular.Request(id)).Result,
                    "get history for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeSuitCommentsWithRedirectOnError("delete comment in case history", "request.Id", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteComment(DeleteCaseHistoryComment.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete comment " + request.Id + " from case"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveComment(CreateCaseHistoryCommentAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save/update comment " + request.Id + " on case " + request.EntityId));
        }
    }
}