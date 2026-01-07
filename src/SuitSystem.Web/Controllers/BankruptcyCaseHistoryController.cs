using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyCaseHistoryController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCaseHistoryController(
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
            return Json(TryCatch(() => _mediator.Send(new GetBankruptcyCaseHistoryAngular.Request(id)).Result,
                    "get history for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("delete comments in bankruptcy case history", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteComment(DeleteBankruptcyCaseHistoryCommentAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete comment " + request.Id + " from bankruptcy case " + request.EntityId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("edit comments in bankruptcy case history", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveComment(CreateBankruptcyCaseHistoryCommentAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save/update comment " + request.Id + " on bankruptcy case " + request.EntityId));
        }
    }
}