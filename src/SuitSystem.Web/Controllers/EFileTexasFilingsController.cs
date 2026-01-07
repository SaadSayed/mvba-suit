using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class EFileTexasFilingsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EFileTexasFilingsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        internal const string SearchLastActionMessage = "search efiletexas filings";
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Search(SearchEFileTexasFilingsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                SearchLastActionMessage));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Index()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupEFileTexasFilingsAngular.Request()).Result,
                    "load efiletexas filings page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtsForCounty(GetCourtsForCountyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get courts for county"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateEFilingCsv(EFileTexasFilingRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateEFilingCsvAngular.Request(requestModel)).Result,
                "Generate EFiling CSV export"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadEFilingCsv()
        {
            return TryCatch(() => _mediator.Send(new DownloadEFilingCsvAngular.Request()).Result,
                "download EFiling CSV export");
        }
    }
}