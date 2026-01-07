using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class CauseListDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CauseListDocumentGenerationController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(GetCauseListDocumentGenerationModel.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "load cause list document generation page for cause list " + request.EntityId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(GenerateCauseList.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "generate cause list type document"));
        }
    }
}