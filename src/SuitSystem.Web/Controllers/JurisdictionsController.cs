using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class JurisdictionsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public JurisdictionsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetJurisdictionAngular.Request(id)).Result,
                    "edit jurisdiction " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListAll()
        {
            return Json(TryCatch(() => _mediator.Send(new ListJurisdictionsAngular.Request(true)).Result, 
                    "list jurisdictions including inactive"), 
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return Json(TryCatch(() => _mediator.Send(new ListJurisdictionsAngular.Request()).Result, 
                    "list jurisdictions excluding inactive"), 
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("save Jurisdiction", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateJurisdictionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new jurisdiction " + request.ContractSortName));
        }

        [RequiresPermissionToChangeLookupDataFor("update Jurisdiction", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateJurisdictionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction " + request.Id));
        }

        [DoesNotWriteToSqlServer]
        [RequiresPermissionToChangeLookupDataFor("add new Jurisdictions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupJurisdictionModel.Request()).Result,
                    "load create-new-Jurisdiction page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateBTotalsPriorities(UpdateBTotalsPrioritiesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction " + request.Id + " B-Totals bucket priorities"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Sort(SortJurisdictions.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "sort jurisdictions for county " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeactivateSelectedSubjurisdictions(DeactivateSelectedSubjurisdictions.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "deactivate multiple subjurisdictions from " + request.Key));
        }

        [RequiresPermissionToChangeLookupDataFor("prepare to upload jurisdiction file", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PrepareJurisdictionFileToUpload(PrepareToUploadFile.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result, "prepare to upload file"));
        }

        [RequiresPermissionToChangeLookupDataFor("upload jurisdiction file", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadJurisdictionFile()
        {
            return Json(TryCatch(() => _mediator.Send(new UploadJurisdictionFile.Request(Request.Form["key"], new HttpPostedFileBaseWrapper(Request.Files[0]))).Result,
                "upload file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrepareJurisdictionFileToDownload(FileDownloadModel2 model)
        {
            return Json(TryCatch(() => _mediator.Send(new PrepareToDownloadFile.Request(nameof(RavenJurisdictionFile), model)).Result,
                "prepare to download file"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadJurisdictionFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadEntityFile.Request(Core.Constants.FilePaths.UploadJurisdictionDocumentsDirectory, nameof(RavenJurisdictionFile))).Result,
                "download file");
        }

        [RequiresPermissionToChangeLookupDataFor("edit jurisdiction files", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult ListFiles(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListJurisdictionFiles.Request(id)).Result,
                    "list jurisdiction files" + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToDeleteUploadedFilesWithRedirectOnError(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteFiles(DeleteJurisdictionFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete uploaded files from " + request.Key));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateFile(UpdateJurisdictionFile.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction file"));
        }
    }
}