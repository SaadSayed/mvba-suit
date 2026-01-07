using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class WorkingSetsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WorkingSetsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ExportSelectedCasesToRavenDb(ExportSuitsToRavenDbByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "export selected cases to ravendb"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddToWorkingSet(AddCasesToWorkingSetAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add to working set"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ShowWorkingSetInfo(ListWorkingSetsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "show working set info"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddNewWorkingSet(CreateWorkingSetAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new working set"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateSaleWorkingSet(CreateSaleWorkingSetAngular.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new sale working set"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateSettingWorkingSet(CreateSettingWorkingSetAngular.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new setting working set"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateNormalWorkingSet(CreateNormalWorkingSetAngular.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new normal working set"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            var user = _mediator.CurrentUser();
            return Json(TryCatch(() => _mediator.Send(new GetWorkingSetsForUserAngular.Request(user)).Result,
                    "list working sets"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(NormalizeWorkingSetDisplayOrderNumbersAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "normalize working set display order numbers"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SetActive(SetActiveWorkingSet.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "set working set as active"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveMultiple(RemoveMultipleFromMyWorkingSetsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "remove multiple from my working sets"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Remove(RemoveFromMyWorkingSetsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "remove from my working sets"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ShareWorkingSetsWithUser(ShareWorkingSetsWithUserAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "share working sets with user " + request.User.SelectedValue?.Key));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtsForCounty(GetCourtsForCountyByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get courts for county " + request.SelectedCountyId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtsForCountyByKey(GetCourtsForCountyByKeyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get courts for county " + request.SelectedCountyKey));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveCases(RemoveCasesFromWorkingSetAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "remove multiple cases from working set " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SortCases(NormalizeCaseDisplayOrderNumbersAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "normalize case display order numbers"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateTaxes(UpdateWorkingSetTaxesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save tax updates for working set "));
        }
    }
}