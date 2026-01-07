using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class BankruptcySearchReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcySearchReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult AdvancedSearch(AdvancedSearchBankruptciesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "search bankruptcies"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Search(SearchBankruptciesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "search bankruptcies with (" + request.Query + ")"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult GenerateAllAdvancedCasesSearchCsvFile(GenerateAllAdvancedBankruptcyCasesCsvFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "generate advanced case search results for download");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult GenerateAllCasesSearchCsvFile(GenerateAllBankruptcyCasesCsvFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "generate case search results for download");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult GenerateSelectedCasesSearchCsvFile(GenerateSelectedBankruptcyCasesCsvFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "generate selected cases for download");
        }
    }
}