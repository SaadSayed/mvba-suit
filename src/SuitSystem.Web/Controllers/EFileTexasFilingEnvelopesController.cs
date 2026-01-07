using System.Linq;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class EFileTexasFilingEnvelopesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EFileTexasFilingEnvelopesController(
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
            return Json(TryCatch(() => _mediator.Send(new ConvertToEFilingEnvelopesOfCaseModel.Request(id)).Result,
                    "list envelopes for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        private const string EditLastActionMessage = "edit envelope ";
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            // this action seems to both get view data and update what is stored
            return Json(TryCatch(() => _mediator.Send(new EditEFileTexasCaseFilingEnvelopeAngular.Request(id)).Result,
                    EditLastActionMessage + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeFilingStatusForWithRedirectOnError("Change filing status to Rejected", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ChangeStatusToRejected(ChangeEFileTexasFilingEnvelopeStatusToRejectedAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "change status of filings in envelope " + request.Id + " to rejected"));
        }

        [RequiresPermissionToChangeFilingStatusForWithRedirectOnError("Change filing status to Accepted", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ChangeStatusToAccepted(ChangeEFileTexasFilingEnvelopeStatusToAcceptedAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "change status of filings in envelope " + request.Id + " to accepted"));
        }

        [RequiresPermissionToChangeFilingStatusForWithRedirectOnError("Cancel", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Cancel(CancelEFileTexasFilingEnvelopeAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "cancel submitting envelope " + request.Id));
        }

        [RequiresPermissionToChangeFilingStatusForWithRedirectOnError("Change filing status to Cancelled", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ChangeStatusToCancelled(ChangeEFileTexasFilingEnvelopeStatusToCancelledAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "change status of filings in envelope " + request.Id + " to cancelled"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Refresh(RefreshEFileTexasFilingEnvelopeAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "refresh efiletexas cached info for case " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupEFileTexasCaseFilingEnvelopeAngular.Request(id)).Result,
                    "start new envelope for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult OptionalServices(GetEFileTexasFilingEnvelopeOptionalServicesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get optional services for document " + request.LegalDocument.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateFilingComment(UpdateEFileTexasFilingEnvelopeCommentAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save filing comment on document filing " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveLeadDocument(CreateLeadDocumentAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result, 
                "add new file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadLeadDocument()
        {
            if (!Request.Form.AllKeys.ToList().Contains("key") || Request.Files.Count == 0)
            {
                var eFilingModel = new NewEFilingModel();
                return Json(TryCatch(() => new SavedModelWithStringId("", Alert.Failure("Something went wrong. Please refresh the page and try again.")), "upload file to envelope " + eFilingModel.CaseId + " on case " + eFilingModel.CaseId));
            }

            var formKey = Request.Form["key"];
            var file = Request.Files[0];
            return Json(TryCatch(() => _mediator.Send(new UploadLeadDocumentAngular.Request(formKey, new HttpPostedFileBaseWrapper(file))).Result, "upload file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult AttachmentDocumentTypes(GetEFileTexasFilingEnvelopeAttachmentDocumentTypesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get attachment document types for document filing " + request.FilingId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveNonLeadDocument(CreateNonLeadDocumentAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "add new file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadNonLeadDocument()
        {
            var formKey = Request.Form["key"];
            var file = Request.Files[0];
            return Json(TryCatch(() => _mediator.Send(new UploadNonLeadDocumentAngular.Request(formKey, new HttpPostedFileBaseWrapper(file))).Result, "upload attachment to envelope"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult DownloadFile(ModelWithIntId model)
        {
            return Json(TryCatch(() => _mediator.Send(new TriggerDownloadEFilingFileAngular.Request(model)).Result,
                "download uploaded file"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadEFileTexasFilingEnvelopeAngular.Request()).Result,
                "download file for document filing");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteEnvelope(DeleteEFileTexasCaseFilingEnvelopeByIdAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete envelope " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteDocumentFiling(DeleteModelWithIntId model)
        {
            return Json(TryCatch(() => _mediator.Send(new DeleteEFileTexasFilingEnvelopeDocumentFilingAngular.Request(model)).Result,
                "delete document filing " + model.Id + " from envelope"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteNonLeadDocument(ModelWithIntId model)
        {
            return Json(TryCatch(() => _mediator.Send(new DeleteEFileTexasFilingEnvelopeNonLeadDocumentAngular.Request(model)).Result,
                "delete non lead document filing " + model.Id + " from envelope"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateServiceAttorney(UpdateEFileTexasFilingEnvelopeServiceContactAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update service contact " + request.EFileTexasServiceContactGuid + " on envelope " + request.EnvelopeId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddServiceContact(AddCustomServiceContactAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add custom service contact " + request.Name + " to envelope " + request.EnvelopeId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateServiceType(UpdateEFileTexasFilingEnvelopeServiceTypeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "change service type to " + request.SelectedServiceTypeKey + " on envelope " + request.EnvelopeId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateSubsequentFilingParticipant(UpdateEFileTexasFilingEnvelopeSubsequentFilingParticipantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "add subsequent filing participant " + request.Id + " to envelope " + request.EnvelopeId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SubmitEnvelope(SubmitEFileTexasFilingEnvelopeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "submit envelope " + request.Id));
        }
    }
}