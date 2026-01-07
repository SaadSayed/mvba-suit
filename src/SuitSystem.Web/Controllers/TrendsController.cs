using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class TrendsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TrendsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadCsv()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateTrendsCsvReportAngular.SessionKey, "Trends Report")).Result,
                "download trends csv report");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateCsv(GenerateTrendsCsvReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate trends csv report"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadWord()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateTrendsWordReport.SessionKey, "Trends Report")).Result,
                "download trends Word report");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateWord(GenerateTrendsReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate trends Word report"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupTrendsReportAngular.Request()).Result,
                    "load trends report page"),
                JsonRequestBehavior.AllowGet);
        }
    }
}