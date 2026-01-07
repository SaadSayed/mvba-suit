using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.ActionFilters.Angular;
using SuitSystem.Web.Controllers.ActionFilters.LastActions.Attributes;

namespace SuitSystem.Web.Controllers
{
    public class BatchesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BatchesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddToBatch(AddToBatchAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add property accounts to batch " + request.BatchKey));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AssignBatchesToUser(AssignBatchesToUserAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "give batches to user " + request.UserKey));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CalculateTaxes(CalculateBatchPropertyAccountTaxesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "calculate taxes as of " + request.TaxCalculationMonth + "/" + request.TaxCalculationYear + " for batch " + request.Key));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [CaseUpdateTracker("create", Order = 100)]
        public JsonResult ContinueToCreateCaseFromBatch(ContinueToCreateCaseFromBatchAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "continue create from batch enterprise property accounts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateBatchAngular.Request request)
        {
            // used by React
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "create a new batch"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateBatchFromAngular.Request request)
        {
            // used by Angular
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "create a new batch"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [CaseUpdateTracker("create", Order = 100)]
        public JsonResult CreateCaseFromBatch(CreateCaseFromSelectedPropertyAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "create case from selected account(s)"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteAccounts(DeleteBatchAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple accounts from batch " + request.BatchKey));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteMultipleBatches(DeleteMultipleBatchesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple batches"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAccountList()
        {
            return TryCatch(() => _mediator.Send(new DownloadBatchWordDocumentAngular.Request()).Result,
                "download batch account list");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAccountExport()
        {
            return TryCatch(() => _mediator.Send(new DownloadBatchExcelDocumentAngular.Request()).Result,
                "download batch account export");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadDelinquentTaxStatements()
        {
            return TryCatch(() => _mediator.Send(new DownloadBatchDelinquentTaxStatementsAngular.Request()).Result,
                "download DelinquentTaxStatements");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadWorksheets()
        {
            return TryCatch(() => _mediator.Send(new DownloadBatchWorksheetsAngular.Request()).Result,
                "download delinquent tax statement");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult LoadAccounts(LoadBatchAccountsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "load accounts for batch " + request.Id));
        }

        [RedirectIfTheIdIsInvalidForRavenType(typeof(RavenBatch), Order = 10)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetBatchAngular.Request(id)).Result,
                    "edit batch"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAccountList(ExportBatchToWordAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate batch account list " + request.BatchId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateAccountExport(ExportBatchToExcelAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate batch account export " + request.BatchId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateDelinquentTaxStatements(GenerateBatchDelinquentTaxStatementsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate delinquent tax statement for " + request.BatchId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateWorksheets(GenerateBatchWorksheetsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate worksheet(s)" + (!(request.BatchId is null) ? " for " + request.BatchId : "")));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListBatchesForUserAngular.Request(_mediator.CurrentUser())).Result,
                    "list batches for current user "),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListUsersForBatches()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListUsersForBatchesAngular.Request()).Result,
                    "list users for batches "),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Sort(SortBatchesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort batches"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupBatchAngular.Request()).Result,
                    "load new batch page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult NormalizeDisplayOrderNumbers(NormalizeBatchDisplayOrderNumbersAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "normalize account display order numbers for batch " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SetDefaultBatch(SetDefaultBatchAngular.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "set default batch"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ShowBatchInfo(ShowBatchInfoAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get the batch details"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateBatchAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update batch " + request.Id));
        }
    }
}