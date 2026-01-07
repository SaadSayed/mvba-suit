using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class CertifiedMailDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CertifiedMailDocumentGenerationController(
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
                "display certified mail document selection screen"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(GenerateCertifiedMail.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "generate certified mail type documents"));
        }
    }
}