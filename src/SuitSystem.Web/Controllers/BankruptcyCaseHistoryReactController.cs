using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyCaseHistoryReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCaseHistoryReactController(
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
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyCaseHistoryReact.Request(id)).Result,
                    "get history for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToChangeBankruptcies("edit bankruptcy cases", Order = 20)]
        public JsonResult DeleteComment(DeleteBankruptcyCaseHistoryCommentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy case history comment " + request.EventId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult GetComment(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyCaseHistoryCommentReact.Request(id)).Result,
                "get bankruptcy case history comment " + id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToChangeBankruptcies("edit bankruptcy cases", Order = 20)]
        public JsonResult CreateComment(CreateBankruptcyCaseHistoryCommentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create comment on bankruptcy case " + request.BankruptcyCaseId));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        [RequiresPermissionToChangeBankruptcies("edit bankruptcy cases", Order = 20)]
        public JsonResult UpdateComment(UpdateBankruptcyCaseHistoryCommentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy case history comment " + request.EventId));
        }
    }
}