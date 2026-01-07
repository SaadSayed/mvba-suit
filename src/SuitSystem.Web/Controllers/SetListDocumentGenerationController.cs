using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SetListDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetListDocumentGenerationController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(EditSetListDocument.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "show set list type document options"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(GenerateSetList.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "generate set list type documents"));
        }
    }
}