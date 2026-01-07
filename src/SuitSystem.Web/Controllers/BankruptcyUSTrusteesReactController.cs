using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyUSTrusteesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyUSTrusteesReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy case US Trustee", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedBankruptcyUSTrusteesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy case US Trustee"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyUSTrusteeReact.Request(id)).Result,
                    "get bankruptcy case US Trustee " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptcies("create bankruptcy case US Trustees", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateBankruptcyUSTrusteeReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create bankruptcy case US Trustee for bankruptcy case " + request.BankruptcyCaseId));
        }

        [RequiresPermissionToChangeBankruptcies("update bankruptcy US Trustees", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyUSTrusteeReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy case US Trustee " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyUSTrusteesReact.Request(id)).Result,
                "list US Trustees for bankruptcy case " + id), JsonRequestBehavior.AllowGet);
        }
    }
}