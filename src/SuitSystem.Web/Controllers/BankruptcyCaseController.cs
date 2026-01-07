using System;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyCaseController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyCaseController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("edit bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetBankruptcyCaseAngular.Request(id)).Result,
                    "edit bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtDistrictsForState(GetCourtDistrictsForStateAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get bankruptcy court districts for state " + (request.SelectedStateKey)));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtDivisionsForStateAndDistrict(GetCourtDivisionsForStateAndDistrictAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get bankruptcy court divisions for state " + request.SelectedStateKey + " and district " + (request.SelectedCourtDistrictKey ?? "")));
        }

        [DoesNotWriteToSqlServer]
        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult New()
        {
            return Json(TryCatch(() => _mediator.Send(new SetupBankruptcyCaseAngular.Request()).Result,
                    "load new bankruptcy case page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateInput(false)]
        [DoesNotWriteToSqlServer]
        public JsonResult PopulateBankruptcyCase(ConvertPacerTextToBankruptcyCaseAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "extract header info from PACER data - " + Environment.NewLine + Environment.NewLine + request.PacerSummary));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("create bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateInput(false)]
        [BankruptcyCaseUpdateTracker("save", Order = 100)]
        public JsonResult Save(CreateBankruptcyCaseAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "create new bankruptcy case"));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("edit bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyCaseUpdateTracker("update", Order = 100)]
        public JsonResult Update(UpdateBankruptcyCaseAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy case " + request.Id));
        }

        [DoesNotWriteToSqlServer]
        [RedirectIfTheIdIsZero(typeof(BankruptcyCase), "id", Order = 10)]
        public JsonResult Details(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetBankruptcyCaseViewModelAngular.Request(id)).Result,
                    "load bankruptcy case page " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("delete bankruptcy cases", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyCaseUpdateTracker("delete", Order = 100)]
        public JsonResult Delete(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new DeleteBankruptcyCaseByIdAngular.Request(id)).Result,
                "delete bankruptcy case " + id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SearchSuitsForBankruptcyCase(SearchSuitsForBankruptcyCaseAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "list bankruptcies for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddSuitsToBankruptcyCase(AddSuitsToBankruptcyCaseAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "select suits for bankruptcy case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveSuitFromBankruptcyCase(RemoveSuitFromBankruptcyCaseAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "remove suits from bankruptcy case " + request.CaseId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("update bankruptcy taxes", Order = 20)]
        public JsonResult ShowTaxes(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupUpdateBankruptcyTaxesAngular.Request(id)).Result,
                    "check taxes for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("update bankruptcy taxes", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateTaxes(SaveUpdatedBankruptcyTaxesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save tax updates for bankruptcy case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ShowUploadFiles(string id)
        {
            var sortModel = new SortModel();
            return Json(TryCatch(() => _mediator.Send(new ShowBankruptcyUploadFilesAngular.Request { Id = id, OrderByDescending = sortModel.OrderByDescending, SortBy = sortModel.SortBy }).Result,
                    "show uploaded files for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SortUploadedFiles(ShowBankruptcyUploadFilesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                    "sort uploaded files for bankruptcy case " + request.Id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToSendLastActions("send last actions for a bankruptcy case")]
        public JsonResult SendLastAction(SendBankruptcyLastActionsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "send last actions for the bankruptcy case " + request.Id));
        }
    }
}