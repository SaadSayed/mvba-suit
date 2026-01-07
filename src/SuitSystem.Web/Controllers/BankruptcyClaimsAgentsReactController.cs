using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyClaimsAgentsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyClaimsAgentsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy case ClaimsAgents", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedBankruptcyClaimsAgentsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete ClaimsAgents "));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyClaimsAgentReact.Request(id)).Result,
                    "get bankruptcy case ClaimsAgent " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptcies("create bankruptcy case ClaimsAgents", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateBankruptcyClaimsAgentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create bankruptcy case ClaimsAgent for bankruptcy case " + request.BankruptcyCaseId));
        }

        [RequiresPermissionToChangeBankruptcies("update bankruptcy ClaimsAgents", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyClaimsAgentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy case ClaimsAgent " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyClaimsAgentsReact.Request(id)).Result,
                "list ClaimsAgents for bankruptcy case " + id), JsonRequestBehavior.AllowGet);
        }
    }
}