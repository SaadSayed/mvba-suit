using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SettingHistoryController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SettingHistoryController(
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
            return Json(TryCatch(() => _mediator.Send(new EditSettingHistory.Request(id)).Result,
                    "get history for setting " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeSettingCommentsWithRedirectOnError("delete comment in setting history", "request.Id", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteComment(DeleteSettingHistoryComment.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete comment " + request.Id + " from setting"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveComment(SaveSettingHistoryComment.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save/update comment " + request.Id + " on setting " + request.EntityId));
        }
    }
}