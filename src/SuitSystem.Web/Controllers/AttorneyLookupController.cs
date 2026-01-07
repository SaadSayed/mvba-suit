using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class AttorneyLookupController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AttorneyLookupController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult SearchAnswerAndPartyAttorneys(FindSuitAttorneysByNameAndBarNumberAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "find suit attorneys by name '" + (request.SearchName ?? "") + "' and bar number '" + (request.SearchBarNumber ?? "")+"'"));
        }
    }
}