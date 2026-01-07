using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class BTotalsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BTotalsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(TriggerGenerateBTotalsReportAngular.SessionKey, "BTotals Report")).Result,
                "Download b-totals report");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(TriggerGenerateBTotalsReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate BTotals report"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSubjurisdictionsForJurisdiction(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSubjurisdictionsForJurisdictionMultiSelectAngular.Request(id, clientOnly:true)).Result,
                    "get subjurisdictions for jurisdiction " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBTotalsReportListForJurisdiction(GetBTotalsReportDataloadsForJurisdictionDropDownListAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get dataloads that have b-total report info for jurisdiction " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupBTotalsAngular.Request()).Result,
                    "load BTotals report page"),
                JsonRequestBehavior.AllowGet);
        }
    }
}