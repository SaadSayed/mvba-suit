using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyPropertyAccountController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyPropertyAccountController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("add bankruptcy tax records", Order = 20)]
        [DoesNotWriteToSqlServer]
        public JsonResult AddTaxRecords(AddSuitTractTaxRecordsToBankruptcyPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add tax records to bankruptcy property account " + request.PropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetNewBankruptcyTractPropertyAccountViewModelAngular.Request(id)).Result,
                    "new property account for bankruptcy tract " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulatePropertyAccount(PopulateBankruptcyPropertyAccountFromBatchPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "populate bankruptcy property account for tract " + request.TractId + " from " + request.EnterprisePropertyAccountId));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CalculateTaxes(CalculateBankruptcyPropertyAccountTaxesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate taxes as of " + request.TaxCalculationMonth + " " + request.TaxCalculationYear + " for bankruptcy property account " + request.PropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CalculateTotalDue(CalculateBankruptcyPropertyAccountTotalDueAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate total due for tax record " + request.TaxRecordId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("delete bankruptcy property account", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyPropertyAccountUpdateTracker("delete", Order = 100)]
        public JsonResult Delete(DeleteBankruptcyPropertyAccountByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy property account " + request.Id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("deactivate bankruptcy property account", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyPropertyAccountUpdateTracker("deactivate", Order = 100)]
        public JsonResult Deactivate(DeactivateBankruptcyPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "deactivate bankruptcy property account " + request.Id));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("reactivate bankruptcy property account", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [BankruptcyPropertyAccountUpdateTracker("reactivate", Order = 100)]
        public JsonResult Reactivate(ReactivateBankruptcyPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "reactivate bankruptcy property account " + request.Id));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBankruptcyPropertyAccountAngularModel.Request(id)).Result,
                    "edit bankruptcy property account " + id),
                JsonRequestBehavior.AllowGet);
        }

        // [Return400ErrorIfTheKeyIsInvalidForType(typeof(Jurisdiction), "request.JurisdictionKey", Order = 10)]
        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("save bankruptcy property account", Order = 20)]
        [BankruptcyPropertyAccountUpdateTracker("save", Order = 100)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateBankruptcyPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save bankruptcy property account for bankruptcy tract " + request.TractId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("update bankruptcy property account", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateBankruptcyPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy property account " + request.Id + " on bankruptcy tract " + request.TractId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteTaxRecord(DeleteBankruptcyPropertyAccountTaxRecordAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete tract tax record " + request.TaxRecordId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteAll(DeleteAllBankruptcyPropertyAccountTaxRecordsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete all tract tax records from property account " + request.PropertyAccountId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteForTaxYear(DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete tract tax records for specific year from property account " + request.PropertyAccountId));
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveEstimatedTaxes(CreateBankruptcyPropertyAccountEstimatedTaxesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save estimated taxes on bankruptcy property account " + request.PropertyAccountId));
        }
    }
}