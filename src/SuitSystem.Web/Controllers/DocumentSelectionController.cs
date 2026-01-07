using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class DocumentSelectionController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DocumentSelectionController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult ValidateSelectionTypeCategories(ValidateDocumentGenerationAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "validate document generation"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSelectionTypeCategories(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetDocumentCategoriesForAngular.Request(id)).Result,
                    "get document categories"),
                JsonRequestBehavior.AllowGet);
        }
    }
}