using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyPropertyAccountsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyPropertyAccountsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CalculateTaxes(CalculateBankruptcyPropertyAccountTaxesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate taxes as of " + request.TaxCalculationMonth + " " + request.TaxCalculationYear + " for bankruptcy property account " + request.PropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CalculateTotalDue(CalculateBankruptcyPropertyAccountTotalDueReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate total due for tax record " + request.TaxRecordId));
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedBankruptcyPropertyAccountsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy property accounts"));
        }

        [RequiresPermissionToChangeBankruptcies("change bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult SetIsActive(ChangeBankruptcyPropertyAccountIsActive.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "change is-active state for bankruptcy property accounts " + request.Id));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyPropertyAccountReactModel.Request(id, _mediator.CurrentTaxCalculationDate())).Result,
                    "get bankruptcy property account " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptcies("create bankruptcy property accounts", Order = 20)]
        [BankruptcyPropertyAccountUpdateTracker("save", Order = 100)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateBankruptcyPropertyAccountReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create bankruptcy property account for bankruptcy tract " + request.TractId));
        }

        [RequiresPermissionToChangeBankruptcies("create bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateMultiple(CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create property accounts on bankruptcy tract " + request.BankruptcyTractId));
        }

        [RequiresPermissionToChangeBankruptcies("update bankruptcy property accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateBankruptcyPropertyAccountReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy property account " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyTractPropertyAccountsReact.Request(id)).Result,
                "list property accounts for bankruptcy tract " + id), JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy tax records", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteTaxRecord(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new DeleteBankruptcyPropertyAccountTaxRecordReact.Request(id)).Result,
                "delete bankruptcy tax record " + id));
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy tax records", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteAllTaxRecords(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new DeleteAllBankruptcyPropertyAccountTaxRecordsReact.Request(id)).Result,
                "delete all bankruptcy tax records from property account " + id));
        }

        [RequiresPermissionToChangeBankruptcies("delete bankruptcy tax records", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteTaxRecordsForTaxYear(DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy tax records for specific year from property account " + request.PropertyAccountId));
        }

        [RequiresPermissionToChangeBankruptcies("create estimated bankruptcy tax records", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateEstimatedTaxRecords(CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create estimated tax records for property account " + request.PropertyAccountId));
        }

        [RequiresPermissionToChangeBankruptcies("create bankruptcy tax records", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateTaxRecords(CreateBankruptcyPropertyAccountTaxRecordsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create bankruptcy tax records for property account " + request.PropertyAccountId));
        }

        [RequiresPermissionToChangeBankruptcies("update bankruptcy tax records", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult UpdateTaxRecords(UpdateBankruptcyPropertyAccountTaxRecordsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy tax records"));
        }
    }
}