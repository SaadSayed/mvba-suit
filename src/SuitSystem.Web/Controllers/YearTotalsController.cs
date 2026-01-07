using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class YearTotalsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public YearTotalsController(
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
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateYearTotalsReportAngular.SessionKey, "Year Totals Report")).Result,
                "download year totals report");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Generate(GenerateYearTotalsReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate Year Totals report"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSubjurisdictionsForJurisdiction(SelectedValueWithId value)
        {
            return AsJson(TryCatch(() => _mediator.Send(new LoadSubjurisdictionsForJurisdictionOrderedByDisplayOrderNumberAngular.Request{ Jurisdiction = new DropDownListRequestModelHavingSelectedValueWithIdOrKey{SelectedValue = new SelectedValueWithIdOrKey{ Id = value.Id}}}).Result,
                "get active client subjurisdictions for jurisdiction " + value.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDataloadsForJurisdiction(SelectedValueWithId value)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetDataloadsForJurisdictionDropDownListAngular.Request(value)).Result,
                "get dataloads that have year total info for jurisdiction " + value.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupYearTotalsAngular.Request()).Result,
                    "load Year Totals report page"),
                JsonRequestBehavior.AllowGet);
        }
    }
}