using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class FormsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public FormsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete form", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteFormByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete clerk " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult DownloadFileKey(FileDownloadModel2 model)
        {
            return Json(TryCatch(() => _mediator.Send(new TriggerDownloadFormsFileAngular.Request(model)).Result,
                "download uploaded file"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadFormBankFileAngular.Request()).Result,
                "download file");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermissionToChangeLookupDataFor("edit form bank", Order = 20)]
//		[RedirectIfTheIdIsNonZeroAndInvalidForRavenType(typeof(RavenForm), Order = 10)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetFormAngular.Request(id)).Result,
                    "edit form " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListFormsBankAngular.Request()).Result,
                    "list form banks"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListInactive()
        {
            return Json(_mediator.Send(new ListFormsBankAngular.Request(true)).Result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("add new form", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ConvertToFormAngularModel.Request()).Result,
                    "load new form page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("save form", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateFormAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new form "));
        }

        [RequiresPermissionToChangeLookupDataFor("update form", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateFormAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update form " + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("upload file to forms bank", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadFile()
        {
            var formKey = Request.Form["key"];
            var file = Request.Files[0];
            return Json(TryCatch(() => _mediator.Send(new UploadFormsFileAngular.Request(formKey, new HttpPostedFileBaseWrapper(file))).Result,
                "upload file"));
        }

        [RequiresPermissionToChangeLookupDataFor("upload file to forms bank", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveFile(CreateFormsFileAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result, "add new file"));
        }

        [RequiresPermissionToChangeLookupDataFor("delete file from forms bank", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteFile(DeleteFormsBankFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete forms bank file"));
        }

        [RequiresPermissionToChangeLookupDataFor("deactivate form", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Deactivate(DeactivateFormAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "deactivate form " + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("reactivate form", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Reactivate(ReactivateFormAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "reactivate form " + request.Id));
        }
    }
}