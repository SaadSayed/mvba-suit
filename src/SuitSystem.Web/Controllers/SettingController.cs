using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    public class SettingController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SettingController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddSettingsToMyWorkingSets(AddSettingsToMyWorkingSetsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "add multiple judgments to my working sets"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateSettingAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save setting " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SortCases(NormalizeSettingCaseDisplayOrderNumbersAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "normalize case display order numbers"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListCases(string id, string referrerId)
        {
            return Json(TryCatch(() => _mediator.Send(new ListSettingCasesAngular.Request(id, referrerId)).Result,
                    "show cases for setting " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new DeleteSettingByIdAngular.Request(id)).Result,
                "delete setting " + id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetSettingAngular.Request(id)).Result,
                    "edit setting " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult EditSettingCases(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSettingCasesAngular.Request(id)).Result,
                    "edit setting " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Index()
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSettingsAngular.Request()).Result,
                    "index settings"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Query(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSettingAngular.Request(id)).Result,
                    "search settings"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(ListSettingsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "list settings"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SettingUpdateTracker(Order = 100)]
        public JsonResult PostJudgments(PostJudgmentsToSettingAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "post judgments for setting " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SettingUpdateTracker(Order = 100)]
        public JsonResult ReinstateCases(ReinstateSettingCasesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reinstate cases on setting"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SettingUpdateTracker(Order = 100)]
        public JsonResult RemoveCases(RemoveSettingCasesAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "remove cases from setting " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [SettingUpdateTracker(Order = 100)]
        public JsonResult ReverseJudgments(ReverseSettingJudgmentsAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "reverse judgments on setting " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult SearchHelp()
        {
//todo add the list to an object so we can call TryCatch
            return Json(_mediator.Send(new GetSettingSearchHelpAngular.Request()).Result,
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult ShowTaxes(string id, string referrerId)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupSettingUpdateTaxesAngular.Request(id, referrerId)).Result,
                    "check taxes for setting " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Order(OrderSettingCasesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "order cases for setting " + request.Id));
        }
    }
}