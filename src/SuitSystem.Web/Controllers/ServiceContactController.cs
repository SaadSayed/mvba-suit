using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class ServiceContactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ServiceContactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PopulateServiceContact(PopulateServiceContactAngular.Request serviceContact)
        {
            return AsJson(TryCatch(() => _mediator.Send(serviceContact).Result,
                "populate service contact"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ServiceContactSearch(SearchServiceContactsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "search service contacts"));
        }
    }
}