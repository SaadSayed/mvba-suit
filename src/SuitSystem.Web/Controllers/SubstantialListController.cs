using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SubstantialListController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SubstantialListController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult Index()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSubstantialListAngular.Request()).Result,
                    "load substantial list search page"),
                JsonRequestBehavior.AllowGet);
        }

        [DoNotLog_LookupData]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult LoadSubjurisdictions(LoadSubjurisdictionsForJurisdictionOrderedByDisplayOrderNumberAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get subjurisdictions on substantial list page for jurisdiction"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult OwnerRequest(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupSubstantialListOwnerAngular.Request(id)).Result,
                    "lookup property owner details for owner " + id + " on substantial list"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Search(SubstantialListRequestModel requestModel)
        {
            return requestModel.ReportBy == nameof(SubstantialListRequestModel.ReportByOwner)
                ? AsJson(TryCatch(() => _mediator.Send(new SearchSubstantialListPropertyOwnersAngular.Request(requestModel)).Result,
                    "search substantial list by property owner"))
                : AsJson(TryCatch(() => _mediator.Send(new SearchSubstantialListPropertyAccountsAngular.Request(requestModel)).Result,
                    "search substantial list by property account"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchAccounts(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SearchSubstantialListPropertyAccountsAngular.Request(requestModel)).Result,
                    "search substantial list by property account"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchOwners(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new SearchSubstantialListPropertyOwnersAngular.Request(requestModel)).Result,
                    "search substantial list by property owner"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateDelinquentTaxStatements(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSubstantialListDelinquentTaxStatementsAngular.Request(requestModel)).Result,
                "download delinquent tax statement"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateDDL(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSubstantialListDDLAngular.Request(requestModel)).Result,
                "download DDL"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTaxRecords(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSubstantialListTaxRecordsAngular.Request(requestModel)).Result,
                "generate tax records for download"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTaxRecordsInMapoutFormat(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSubstantialListTaxRecordsInMapoutFormatAngular.Request(requestModel)).Result,
                "generate tax records in mapout format for download"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadSubstantialList()
        {
            return TryCatch(() => _mediator.Send(new DownloadSubstantialListExportedWordDocumentAngular.Request()).Result,
                "download substantial list");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadDDL()
        {
            return TryCatch(() => _mediator.Send(new DownloadDelinquentTaxStatementRouteInfoAngular.Request()).Result,
                "download DDL");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadTaxRecords()
        {
            return TryCatch(() => _mediator.Send(new DownloadSubstantialListTaxRecordsAngular.Request()).Result,
                "download tax records");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadTaxRecordsInMapoutFormat()
        {
            return TryCatch(() => _mediator.Send(new DownloadSubstantialListTaxRecordsInMapoutFormatAngular.Request()).Result,
                "download tax records in mapout format");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAccountExport()
        {
            return TryCatch(() => _mediator.Send(new DownloadSubstantialListExportedExcelDocumentAngular.Request()).Result,
                "download account export");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSubstantialList(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportSubstantialListToWordAngular.Request(requestModel)).Result,
                nameof(GenerateSubstantialList)+" for jurisdiction " + requestModel.Jurisdiction.SelectedValue?.Value));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAccountExport(SubstantialListRequestModel requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportSubstantialListToExcelAngular.Request(requestModel)).Result,
                nameof(GenerateAccountExport)+" for jurisdiction " + requestModel.Jurisdiction.SelectedValue?.Value));
        }
    }
}