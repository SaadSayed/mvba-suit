using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class ClaimantController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ClaimantController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupNewBankruptcyCaseClaimant.Request(id)).Result,
                    "load new claimant page for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("delete claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new DeleteBankruptcyClaimantByIdAngular.Request(id)).Result,
                "delete claimant " + id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetBankruptcyClaimantAngular.Request(id)).Result,
                    "edit claimant " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("update claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateBankruptcyClaimantAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save claimant " + request.Id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("reactivate claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Reactivate(ReactivateBankruptcyClaimantAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reactivate claimant " + request.Id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("deactivate claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateBankruptcyClaimantAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "deactivate claimant " + request.Id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add or change claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SelectJurisdictionsForCounty(SelectBankruptcyClaimantJurisdictionsForCountyAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "select jurisdictions for county on bankruptcy case " + request.BankruptcyCaseId, updateUserLastAction:false));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add or change claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetRelatedJurisdictions(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetBankruptcyClaimantJurisdictionsAngular.Request(id)).Result,
                    "get jurisdictions related to bankruptcy case " + id, updateUserLastAction: false),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add or change claimants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateBankruptcyClaimantAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save new claimant on bankruptcy case " + request.BankruptcyCaseId));
        }
    }
}