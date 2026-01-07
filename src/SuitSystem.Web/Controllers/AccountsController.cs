using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class AccountsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AccountsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteHold(RemoveAccountHoldAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete a hold from a property account - " + Core.Constants.Routes.AccountDetails(request.EnterprisePropertyAccountId)));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Details(GetEnterprisePropertyAccountDetailsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "load details for a property account - " + Core.Constants.Routes.AccountDetails(request.EnterprisePropertyAccountId)),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetEnterprisePropertyAccountDetails(string id)
        {
            // this action is only used in ui tests
            return AsJson(TryCatch(() => _mediator.Send(new GetEnterprisePropertyAccountDetailsAngular.Request(id)).Result,
                    "load details for a property account - " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAccountExport()
        {
            return TryCatch(() => _mediator.Send(new DownloadAccountExport.Request()).Result,
                "download account export");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAccountList()
        {
            return TryCatch(() => _mediator.Send(new DownloadAccountList.Request()).Result,
                "download account list");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAccountExport(GenerateAccountExportToCsvAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "Generate ViewAccounts Export"));
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTaxRecordsInMapoutFormat(GenerateAccountSearchTaxRecordsInMapoutFormatAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate account search tax records in mapout format for download"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAccountList(GenerateAccountListAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate account list for jurisdiction " + request.Jurisdiction.SelectedValue?.Key));
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult Index()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetPropertySearchRequestAngularModel.Request()).Result,
                "get the view accounts page - " + Core.Constants.Routes.AccountList()));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MarkReturned(MarkAccountReturnedByIdAngular.Request r) // for some reason Microsoft's deserializer gets confused if this variable is named "request"
        {
            return AsJson(TryCatch(() => _mediator.Send(r).Result,
                "mark " + r.EnterprisePropertyAccountId + " as returned"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MarkMultipleAccountsReturned(MarkMultipleAccountsReturnedAngular.Request requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "mark multiple accounts as returned"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveReturnDate(RemoveReturnDateFromAccountAngular.Request requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "remove mail return date from " + requestModel.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveMultipleReturnDates(RemoveMultipleReturnDatesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "remove mail return dates from multiple accounts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveHold(AddHoldToOneAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add a " + request.HoldKey + " hold to a property account - " + Core.Constants.Routes.AccountDetails(request.EnterprisePropertyAccountId)));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveHoldsForMultipleAccounts(AddHoldToMultipleAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add hold " + request.HoldKey + " to multiple property accounts"));
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchAccountsWithTextToCreateCase(SearchAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search accounts with jurisdiction " + (request.JurisdictionKey ?? "") + " name " + (request.SearchName ?? "") + " number " + (request.SearchAccountNumber ?? "") + " geo " + (request.SearchGeoNumber ?? "") + " " + (request.IncludeZeroDue ? "Include" : "Exclude") + " zero due to add case"));
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchAccountsToAddTract(SearchAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search accounts with jurisdiction " + (request.JurisdictionKey ?? "") + " name " + (request.SearchName ?? "") + " number " + (request.SearchAccountNumber ?? "") + " geo " + (request.SearchGeoNumber ?? "") + " " + (request.IncludeZeroDue ? "Include" : "Exclude") + " zero due to add tract"));
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchAccountsToAddTractPropertyAccount(SearchAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search accounts with jurisdiction " + (request.JurisdictionKey ?? "") + " name " + (request.SearchName ?? "") + " number " + (request.SearchAccountNumber ?? "") + " geo " + (request.SearchGeoNumber ?? "") + " " + (request.IncludeZeroDue ? "Include" : "Exclude") + " zero due to add tract property account"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateAccountData(UpdateAccountDataAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update account data on a property account - " + Core.Constants.Routes.AccountDetails(request.EnterprisePropertyAccountId)));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateLegalStatusInfo(UpdateAccountLegalStatusInfoAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update legal status info on a property account - " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetAddTaxesForYearModel(GetAddAccountTaxesForYearAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add taxes to enterprise property account " + request.EnterprisePropertyAccountId + " for TaxYear " + request.AddTaxYear));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveNewTaxes(CreateAccountTaxesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new taxes to enterprise property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateTaxes(UpdateAccountTaxesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save taxes on enterprise property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteTaxRecord(DeleteAccountTaxRecordAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete taxes from enterprise property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteTaxRecordsByYear(DeleteAccountTaxRecordsByYearAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete taxes for year " + request.TaxYear + " from enterprise property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteAllTaxRecords(DeleteAllTaxRecordsFromAccountAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete all taxes from enterprise property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadDelinquentTaxStatement()
        {
            return TryCatch(() => _mediator.Send(new DownloadDelinquentTaxStatementAngular.Request()).Result,
                "download delinquent tax statement");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadWorksheet()
        {
            return TryCatch(() => _mediator.Send(new DownloadWorksheetAngular.Request()).Result,
                "download worksheet");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateDelinquentTaxStatement(GenerateDelinquentTaxStatementAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate delinquent tax statement for " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateWorksheet(GenerateWorksheetAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate worksheet for " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateComment(AddPropertyAccountHistoryCommentAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "create new property account history for property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateComment(UpdatePropertyAccountHistoryCommentAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update existing property account history for property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteComment(DeletePropertyAccountHistoryCommentAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete property account history with hash " + request.Hash + " from property account " + request.EnterprisePropertyAccountId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult HoldReportIndex()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupHoldReportAngular.Request()).Result,
                    "load hold report search page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchHolds(SearchPropertyAccountsWithHoldsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search holds"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveHoldsFromMultipleAccounts(RemoveHoldsFromMultipleAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "remove holds from multiple property accounts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemoveOneOrAllHoldsFromMultipleAccounts(RemoveMultipleHoldsFromMultipleAccountsAngular.Request requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "remove one or all holds from multiple property accounts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateHoldReport(GenerateHoldReportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate hold report"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadHoldReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadHoldReportAngular.Request()).Result,
                "download hold report");
        }
    }
}