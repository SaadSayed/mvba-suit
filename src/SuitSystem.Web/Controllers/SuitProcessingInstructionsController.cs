using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class SuitProcessingInstructionsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SuitProcessingInstructionsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            var parts = id.Split('|');
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitProcessingInstructionAngular.Request(parts[0], parts.Length > 1 ? parts[1] : null)).Result,
                    "edit SuitProcessingInstruction " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListSuitProcessingInstructionsAngular.Request()).Result,
                    "list active SuitProcessingInstructions"),
                JsonRequestBehavior.AllowGet);
        }
    }
}