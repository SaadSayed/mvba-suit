using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class MiscellaneousDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MiscellaneousDocumentGenerationController(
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
                "display miscellaneous document generation form " + request.EntityId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(DocumentGenerationRequestModel model)
        {
            return Json(TryCatch(() => _mediator.Send(new GenerateMiscellaneousDocument.Request(model)).Result,
                "generate miscellaneous documents"));
        }
    }
}