using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class StatisticsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public StatisticsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult DisplaySummary(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DisplayStatisticsSummaryAngular.Request(statisticRequestModel)).Result,
                "display statistic summary report"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult DisplayDetails(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DisplayStatisticsDetailsAngular.Request(statisticRequestModel)).Result,
                "display statistic details report"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateBankruptcySummaryStatistics(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateBankruptcySummaryStatisticsAngular.Request(statisticRequestModel)).Result,
                "generate bankruptcy statistic summary"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateBankruptcyStatusStatistics(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateBankruptcyStatusDetailsStatisticsAngular.Request(statisticRequestModel)).Result,
                "generate bankruptcy status statistic"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateBankruptcyDocumentStatistics(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateBankruptcyDocumentDetailsStatisticsAngular.Request(statisticRequestModel)).Result,
                "generate bankruptcy document statistic"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSuitSummaryStatistics(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSuitSummaryStatisticsAngular.Request(statisticRequestModel)).Result,
                "generate suit statistic summary"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateMassMailSummaryStatistics(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateMassMailSummaryStatisticsAngular.Request(statisticRequestModel)).Result,
                "generate mass mail statistic summary"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateMassMailDetailStatistics(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateMassMailDetailStatisticsAngular.Request(statisticRequestModel)).Result,
                "generate mass mail statistic details"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSuitDetailsStatistics(StatisticRequestComponentModel statisticRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSuitDetailsStatisticsAngular.Request(statisticRequestModel)).Result,
                "generate suit statistic details"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadStatisticsAngular.Request()).Result,
                "download suit statistics");
        }

        [DoNotLog_LookupData]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult LoadSubjurisdictionsForJurisdiction(GetSubjurisdictionsForJurisdictionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get subjurisdictions for selected jurisdiction"));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupStatisticsAngular.Request()).Result,
                    "start new statistic report"),
                JsonRequestBehavior.AllowGet);
        }
    }
}