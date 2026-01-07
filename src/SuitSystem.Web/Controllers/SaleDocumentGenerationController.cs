using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class SaleDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleDocumentGenerationController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(DocumentSelectorComponentModel model)
        {
            return Json(TryCatch(() => _mediator.Send(new EditSaleDocument.Request(model)).Result,
                "display sale document selection screen"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate2(SaleDocumentGenerationComponentModel model)
        {
            return Json(TryCatch(() => _mediator.Send(new GenerateSaleDocument.Request(model)).Result,
                "generate sale type documents"));
        }
    }
}