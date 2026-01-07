using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.Actions;

namespace SuitSystem.Web.Controllers
{
    public class SearchController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Index()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitCaseSearchHome.Request()).Result,
                    "load case search page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        [DoNotLog_LookupData]
        public JsonResult AdvancedHome()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetAdvancedSuitCaseSearchHome.Request()).Result,
                    "load advanced case search page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Search(SearchSuitCases.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search cases"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSuitKeywordSearchCsvFile(GenerateSuitKeywordSearchCsvFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate keyword search results for download as csv"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAdvancedCitationSearchCsvFile(GenerateAllAdvancedSuitCaseCitationsCsvFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate advanced citations search results for download as csv"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAdvancedCitationSearchWordFile(GenerateAllAdvancedSuitCitationsWordFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate advanced citations search results for download as word"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAdvancedCaseSearchLinePerCaseCsvFile(GenerateAllAdvancedSuitCasesLinePerCaseCsvFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate advanced case search line-per-case results for download"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSelectedCasesSearchLinePerCaseCsvFile(GenerateSelectedSuitCaseLinePerCaseCsvFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate selected cases line-per-case for download to csv"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAdvancedCaseSearchLinePerAccountCsvFile(GenerateAllAdvancedSuitCasesLinePerAccountCsvFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate advanced case search line-per-account results for download"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSelectedCasesSearchLinePerAccountCsvFile(GenerateSelectedSuitCaseLinePerAccountCsvFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate selected cases line-per-account for download to csv"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAdvancedCaseSearchWordFile(GenerateAllAdvancedSuitCasesWordFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate advanced case search results for download to word"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSelectedCasesSearchWordFile(GenerateSelectedSuitCaseWordFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate selected cases for download to work"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSelectedCitationsSearchWordFile(GenerateSelectedSuitCitationsWordFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate selected citations for download to word"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSelectedCitationsSearchCsvFile(GenerateSelectedSuitCitationsCsvFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate selected citations for download to csv"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAdvancedCitationSearchCsvFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadAdvancedSuitCitationSearchCsvFile.Request()).Result,
                "download advanced citation search results to csv");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAdvancedCaseSearchLinePerCaseCsvFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadAdvancedSuitCaseSearchLinePerCaseCsvFile.Request()).Result,
                "download advanced case search line-per-case results to csv");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAdvancedCaseSearchLinePerAccountCsvFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadAdvancedSuitCaseSearchLinePerAccountCsvFile.Request()).Result,
                "download advanced case search line-per-account results to csv");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAdvancedCaseSearchWordFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadAdvancedSuitCaseSearchWordFile.Request()).Result,
                "download advanced case search results as word");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAdvancedCitationSearchWordFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadAdvancedSuitCitationSearchWordFile.Request()).Result,
                "download advanced citation search results as word");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdatePartiesForSelectedCases(UpdatePartiesForSelectedSuitCases.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update parties for selected cases"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchCases(AdvancedSearchSuitCases.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search cases"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchCitations(SearchSuitCaseDefendantCitations.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search citations"));
        }
    }
}