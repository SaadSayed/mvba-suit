using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommonDefendantFilesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonDefendantFilesReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListCommonDefendantFilesReact.Request(id)).Result,
                    "list files for common defendant " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("upload file to common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Upload()
        {
            var files = Request.Files;
            var firstFile = files[0];

            var fileDescription = Request.Form[nameof(UploadCommonDefendantFileReact.Request.FileDescription)];
            bool.TryParse(Request.Form[nameof(UploadCommonDefendantFileReact.Request.IsPublic)], out var isPublic);
            var commonDefendantId = Request.Form[nameof(UploadCommonDefendantFileReact.Request.CommonDefendantId)];

            var wrapper = new HttpPostedFileBaseWrapper(firstFile);
            return AsReactJson(TryCatch(() => _mediator.Send(new UploadCommonDefendantFileReact.Request
                {
                    CommonDefendantId = commonDefendantId,
                    File = wrapper,
                    FileDescription = fileDescription,
                    IsPublic = isPublic
                }).Result,
                "upload common defendant file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download(DownloadCommonDefendantFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "download common defendant file");
        }

        [RequiresPermissionToDeleteUploadedFiles(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteCommonDefendantFilesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete uploaded common defendant files"));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateCommonDefendantFileReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update common defendant file"));
        }
    }
}