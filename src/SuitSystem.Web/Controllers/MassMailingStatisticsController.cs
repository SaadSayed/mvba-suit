using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class MassMailingStatisticsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MassMailingStatisticsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Fetch(MassMailingStatisticsRequestComponentModel massMailingReportRequestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new FetchMassMailStatisticsAngular.Request(massMailingReportRequestModel)).Result,
                "fetch mass mailing statistics"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupMassMailingStatisticsAngular.Request()).Result,
                    "start new mass mailing statistics"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDataDependentFilters(MassMailingStatisticsRequestComponentModel model)
        {
            return Json(_mediator.Send(new GetMassMailingStatisticsDataDependentFiltersAngular.Request(model)).Result,
                "get requesters and operators");
        }
    }
}