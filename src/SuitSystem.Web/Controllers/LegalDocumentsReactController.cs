using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class LegalDocumentsReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LegalDocumentsReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Delete)]
        public JsonResult Delete(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new MarkLegalDocumentAsDeletedReact.Request(id)).Result,
                "delete legal document " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("edit legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetLegalDocumentReact.Request(id)).Result,
                    "edit legal document " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("list legal documents", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(_mediator.Send(new ListLegalDocumentsReact.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("create legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateLegalDocumentReact.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "save new legal document: " + requestModel.Name));
        }

        [RequiresPermissionToChangeLookupDataFor("update legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateLegalDocumentReact.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "update legal document " + requestModel.Id));
        }
    }
}