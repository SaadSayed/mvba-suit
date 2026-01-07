using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    public class CaseController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeactivateSelectedTracts(DeactivateSelectedSuitCaseTractsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "deactivate multiple suit tracts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ReactivateSelectedTracts(ReactivateSelectedSuitCaseTractsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reactivate multiple suit tracts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeactivateSelectedDefendants(DeactivateSelectedSuitCaseDefendantsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "deactivate multiple suit defendants"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ReactivateSelectedDefendants(ReactivateSelectedSuitCaseDefendantsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reactivate multiple suit defendants"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CalculateTaxes(CalculateSuitCaseTotalTaxAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate taxes as of " + request.TaxCalculationMonth + "/" + request.TaxCalculationYear + " for suit case " + request.Id));
        }

        [DoesNotWriteToSqlServer] // we don't use NHibernate transaction to delete it
        [AcceptVerbs(HttpVerbs.Post)]
        [CaseUpdateTracker("delete", Order = 100)]
        public JsonResult Delete(DeleteSuitCaseByIdAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [CaseUpdateTracker("reactivate", Order = 100)]
        public JsonResult Reactivate(ReactivateSuitCaseByIdAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reactivate suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateSuitCaseByIdAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "deactivate suit case " + request.CaseId));
        }

        private const string DetailsLastActionMessage = "load suit case page for case ";
        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Details(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetSuitCaseDetailsAngular.Request(id)).Result,
                    DetailsLastActionMessage + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SearchBankruptciesForCase(SearchBankruptciesForSuitCaseAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "select bankruptcies for suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddBankruptciesToCase(AddBankruptciesToSuitCaseAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add bankruptcies for suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveBankruptcyFromCase(RemoveBankruptcyFromCaseAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "remove bankruptcy from suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SendLastAction(SendSuitCaseLastActionsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "send last actions for the suit case " + request.Id));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetSuitCaseAngular.Request(id)).Result,
                    "load suit case " + id + " edit page by db id"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtsForCounty(GetCourtsForCounty.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get courts for county " + request.CountyId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSuitCaseAngular.Request(id)).Result,
                    "load new suit case page for suit type " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [CaseUpdateTracker("save", Order = 100)]
        public JsonResult Save(CreateSuitCaseAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save suit case"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [CaseUpdateTracker("update", Order = 100)]
        public JsonResult Update(UpdateSuitCaseAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult ShowTaxes(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupUpdateSuitTaxesAngular.Request(id)).Result,
                    "check taxes for suit case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateTaxes(SaveUpdatedSuitCaseTaxesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save tax updates for suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ShowUploadFiles(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new ShowSuitCaseFilesAngular.Request { Id = id }).Result,
                    "show uploaded files for suit case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SortUploadedFiles(ShowSuitCaseFilesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                    "sort uploaded files for suit case " + request.Id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateParties(UpdateSuitCasePartiesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "update parties for suit case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Activity()
        {
            return Json(TryCatch(() => _mediator.Send(new GetRecentSuitCaseActivityAngular.Request()).Result,
                    "get recent suit case activity"),
                JsonRequestBehavior.AllowGet);
        }
    }
}