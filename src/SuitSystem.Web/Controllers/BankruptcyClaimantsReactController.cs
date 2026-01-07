using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyClaimantsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyClaimantsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyClaimantReact.Request(id)).Result,
                    "get bankruptcy claimant " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToChangeBankruptcies("create bankruptcy claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateMultiple(CreateMultipleBankruptcyClaimantsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create multiple claimants on bankruptcy case " + request.BankruptcyCaseId));
        }

        [RequiresPermissionToChangeBankruptcies("update bankruptcy claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyClaimantReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy claimant " + request.Id));
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedBankruptcyClaimantsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy claimants"));
        }

        [RequiresPermissionToChangeBankruptcies("change bankruptcy claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult SetIsActive(ChangeBankruptcyClaimantIsActive.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "change is-active state for bankruptcy claimant " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetClaimantJurisdictionsForCounties(GetBankruptcyClaimantJurisdictionsForCountiesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "get jurisdictions for selected counties", updateUserLastAction: false));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetPotentialClaimantJurisdictionsForBankruptcy(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyPotentialClaimantJurisdictionsReact.Request(id)).Result,
                    "get jurisdictions related to bankruptcy case " + id, updateUserLastAction: false),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyClaimantsReact.Request(id)).Result,
                "list claimants for bankruptcy case " + id), JsonRequestBehavior.AllowGet);
        }
    }
}