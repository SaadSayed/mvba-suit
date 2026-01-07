using System.Linq;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class TeaReportController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TeaReportController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToChangeTeaDataWithRedirectOnError(Order = 20)]
        public JsonResult Disable(DisableTeaSchoolDistrictAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "disable school district " + request.SchoolDistrict.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSingleTeaSummaryReport(GenerateSingleTeaSummaryReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate single tea summary report"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            // schoolDistrictId, year
            var parts = id.Split('_');

            var schoolDistrictId = parts.First();
            var fiscalYear = parts.Last();

            return AsJson(TryCatch(() => _mediator.Send(new GetTeaSchoolDistrictAngular.Request(schoolDistrictId, fiscalYear)).Result,
                    "edit school district " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToChangeTeaDataWithRedirectOnError(Order = 20)]
        public JsonResult Enable(EnableTeaSchoolDistrictAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "enable school district " + request.SchoolDistrict.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult LoadSchoolDistrictsForCounties(GetSchoolDistrictsForCountiesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get school districts for counties"));
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListErrors(ListTeaEntriesWithErrorsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "list school districts"));
        }

        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupTeaReportAngular.Request()).Result,
                    "start new school district"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTeaSummaryReport(GenerateTeaSummaryReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate tea summary report"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTeaLevyCollectionReport(GenerateTeaLevyCollectionReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate tea levy collection report"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTeaDelinquentCollectionReport(GenerateTeaDelinquentCollectionReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate tea delinquent collection report"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTeaFirstYearCollectionReport(GenerateTeaFirstYearCollectionReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate tea first year collection report"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadTeaReportAngular.Request()).Result,
                "download tea report");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToChangeTeaDataWithRedirectOnError(Order = 20)]
        public JsonResult Save(SaveTeaSchoolDistrictAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save school district"));
        }
    }
}