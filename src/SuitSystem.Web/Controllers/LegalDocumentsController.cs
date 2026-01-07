using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class LegalDocumentsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LegalDocumentsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("edit legal document filing code configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ConfigureFilingCodes(string id, string referrerId)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ConfigureLegalDocumentFilingCodesAngular.Request(id, referrerId)).Result,
                    "configure codes for " + id + " with referrer " + referrerId),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("delete legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteLegalDocumentByIdAngular.Request(id)).Result,
                "delete legal document " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("edit legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetLegalDocumentAngular.Request(id)).Result,
                    "edit legal document " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("list legal documents", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return Json(_mediator.Send(new ListLegalDocumentsAngular.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("create new legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupLegalDocumentAngular.Request()).Result,
                    "setup new legal document page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult NormalizeDisplayOrderNumbers(NormalizeLegalDocumentDisplayOrderNumbersAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "normalize legal document display order numbers"));
        }

        [RequiresPermissionToChangeLookupDataFor("create legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateLegalDocumentAngular.Request requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "save new legal document: " + requestModel.Name));
        }

        [RequiresPermissionToChangeLookupDataFor("update legal document", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateLegalDocumentAngular.Request requestModel)
        {
            return AsJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "update legal document " + requestModel.Id));
        }
    }
}