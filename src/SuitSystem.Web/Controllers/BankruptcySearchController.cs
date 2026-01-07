using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class BankruptcySearchController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcySearchController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult AdvancedHome()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupBankruptcyCaseAdvancedSearchAngular.Request()).Result,
                    "load bankruptcy case advanced search page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult Home()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupBankruptcySearchAngular.Request()).Result, "load bankruptcy case search page"), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult AdvancedSearch(AdvancedSearchBankruptciesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search bankruptcies"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Search(SearchBankruptciesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search bankruptcies with (" + request.Query + ")"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAllAdvancedCasesSearchCsvFile(GenerateAllAdvancedBankruptcyCasesCsvFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate advanced case search results for download"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAllCasesSearchCsvFile(GenerateAllBankruptcyCasesCsvFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate case search results for download"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSelectedCasesSearchCsvFile(GenerateSelectedBankruptcyCasesCsvFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate selected cases for download"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAdvancedCaseSearchCsvFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadAdvancedBankruptcyCaseSearchCsvFileAngular.Request()).Result,
                "download advanced bankruptcy case search results");
        }
    }
}