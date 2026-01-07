using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class LetterDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LetterDocumentGenerationController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(GetDocumentGenerationDetailsPageModel.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "display letter document generation form for judgment " + request.EntityId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(GenerateLetter.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "generate letter documents"));
        }
    }
}