using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SummaryReportController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SummaryReportController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSummaryReport(GenerateSummaryReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate summary report"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadSummaryReportAngular.Request()).Result,
                "download summary report");
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSummaryReportAngular.Request()).Result,
                    "start new summary report"),
                JsonRequestBehavior.AllowGet);
        }
    }
}