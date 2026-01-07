using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class NoticeOfTrialDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NoticeOfTrialDocumentGenerationController(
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
                "display notice of trial document selection screen"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(NoticeOfTrialDocumentGenerationComponentModel model)
        {
            return Json(TryCatch(() => _mediator.Send(new GenerateNoticeOfTrialDocument.Request(model)).Result,
                "generate notice of trial type documents for " + model.DocumentGeneration.EntityType + " " + model.DocumentGeneration.EntityId));
        }
    }
}