using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class AccountsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AccountsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchAccountsToAddTract(SearchAccountsToAddTractReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "search accounts with jurisdiction " + (request.JurisdictionKey ?? "") + " name " + (request.SearchName ?? "") + " number " + (request.SearchAccountNumber ?? "") + " geo " + (request.SearchGeoNumber ?? "") + " " + (request.IncludeZeroDue ? "Include" : "Exclude") + " zero due to add tract"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchAccountsToAddBankruptcyTract(SearchAccountsToAddBankruptcyTractReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "search accounts with jurisdiction " + (request.JurisdictionKey ?? "") + " name " + (request.SearchName ?? "") + " number " + (request.SearchAccountNumber ?? "") + " geo " + (request.SearchGeoNumber ?? "") + " " + (request.IncludeZeroDue ? "Include" : "Exclude") + " zero due to add tract"));
        }
    }
}