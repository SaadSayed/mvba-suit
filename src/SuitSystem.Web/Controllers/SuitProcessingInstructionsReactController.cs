using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class SuitProcessingInstructionsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SuitProcessingInstructionsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(GetSuitProcessingInstructionReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                    "get SuitProcessingInstruction for jurisdiction " + request.JurisdictionKey + " county "+request.CountyKey),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListSuitProcessingInstructionsReact.Request()).Result,
                    "list active SuitProcessingInstructions"),
                JsonRequestBehavior.AllowGet);
        }
    }
}