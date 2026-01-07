using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    public class TractPropertyAccountController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractPropertyAccountController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult AddTaxRecords(AddTractPropertyAccountTaxRecordsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add tax records to tract property account " + request.PropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult TractJurisdictions(string id)
        {
            // todo move to Lists/TractJurisdictions
            return AsJson(TryCatch(() => _mediator.Send(new ListTractJurisdictionsAngular.Request(id)).Result,
                    "get jurisdictions for tract id" + id, updateUserLastAction:false),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CalculateTaxes(CalculateTractPropertyAccountTaxesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate taxes for property account " + request.PropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CalculateTotalDue(CalculateTractPropertyAccountTotalDueAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate total due for tax record " + request.TaxRecordId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateTractPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "deactivate property account " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [TractPropertyAccountUpdateTracker("delete", Order = 100)]
        public JsonResult Delete(DeleteTractPropertyAccountByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete property account " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitCaseTractPropertyAccountAngular.Request(id, calculationDate)).Result,
                    "edit property account " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSuitTractPropertyAccountAngular.Request(id)).Result,
                    "start a new property account for tract " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [TractPropertyAccountUpdateTracker("reactivate", Order = 100)]
        public JsonResult Reactivate(ReactivateTractPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "reactivate property account " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [TractPropertyAccountUpdateTracker("save", Order = 100)]
        public JsonResult Save(CreateSuitPropertyAccountAngular.Request r) // Json does not map correctly if this is named "request"
        {
            return AsJson(TryCatch(() => _mediator.Send(r).Result,
                "save property account"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulatePropertyAccount(PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "populate property account"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSuitPropertyAccountAngular.Request r) // Json does not map correctly if this is named "request"
        {
            return AsJson(TryCatch(() => _mediator.Send(r).Result,
                "update property account"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteTaxRecord(DeleteTractTaxRecordByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete tract tax record " + request.TaxRecordId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteAll(DeleteAllTractPropertyAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete all tract tax records from property account " + request.PropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteForTaxYear(DeleteAllTractPropertyAccountForTaxYearAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete tract tax records for specific year from property account " + request.PropertyAccountId));
        }
    }
}