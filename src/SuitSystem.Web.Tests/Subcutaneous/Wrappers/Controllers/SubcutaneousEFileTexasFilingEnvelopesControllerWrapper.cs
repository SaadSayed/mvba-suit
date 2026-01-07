using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEFileTexasFilingEnvelopesControllerWrapper
    {

        public static EFilingEnvelopesOfCaseModel List(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, EFilingEnvelopesOfCaseModel>(c => c.List(id));
            result.VerifySuccess();
            return result;
        }

        public static EFilingEnvelopeModel2 Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, EFilingEnvelopeModel2>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert ChangeStatusToRejected(ChangeEFileTexasFilingEnvelopeStatusToRejectedAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.ChangeStatusToRejected(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ChangeStatusToAccepted(ChangeEFileTexasFilingEnvelopeStatusToAcceptedAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.ChangeStatusToAccepted(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Cancel(CancelEFileTexasFilingEnvelopeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.Cancel(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ChangeStatusToCancelled(ChangeEFileTexasFilingEnvelopeStatusToCancelledAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.ChangeStatusToCancelled(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Refresh(RefreshEFileTexasFilingEnvelopeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.Refresh(request));
            result.VerifySuccess();
            return result;
        }

        public static EFilingEnvelopeModel2 New(string id, string errorMessage=null, bool expectSuccess=true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, EFilingEnvelopeModel2>(c => c.New(id));
            result.VerifySuccess(errorMessage, expectSuccess);
            return result;
        }

        public static OptionalServicesModel OptionalServices(OptionalServicesModel model)
        {
            var request = model.MapToRequest<GetEFileTexasFilingEnvelopeOptionalServicesAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, OptionalServicesModel>(c => c.OptionalServices(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateFilingComment(UpdateEFileTexasFilingEnvelopeCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.UpdateFilingComment(request));
            result.VerifySuccess();
            return result;
        }

        public static SessionModel SaveLeadDocument(CreateLeadDocumentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, SessionModel>(c => c.SaveLeadDocument(request));
            result.VerifySuccess();
            return result;
        }

        public static SavedModelWithStringId UploadLeadDocument()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, SavedModelWithStringId>(c => c.UploadLeadDocument());
            result.VerifySuccess();
            return result;
        }

        public static DocumentTypeModel AttachmentDocumentTypes(GetEFileTexasFilingEnvelopeAttachmentDocumentTypesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, DocumentTypeModel>(c => c.AttachmentDocumentTypes(request));
            result.VerifySuccess();
            return result;
        }

        public static SessionModel SaveNonLeadDocument(CreateNonLeadDocumentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, SessionModel>(c => c.SaveNonLeadDocument(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UploadNonLeadDocument()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.UploadNonLeadDocument());
            result.VerifySuccess();
            return result;
        }

        public static Alert DownloadFile(ModelWithIntId model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.DownloadFile(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteEnvelope(int id)
        {
            var request = new DeleteEFileTexasCaseFilingEnvelopeByIdAngular.Request
            {
                Id = id.ToString()
            };
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.DeleteEnvelope(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteDocumentFiling(DeleteModelWithIntId model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.DeleteDocumentFiling(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteNonLeadDocument(DeleteModelWithIntId model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.DeleteNonLeadDocument(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateServiceAttorney(UpdateEFileTexasFilingEnvelopeServiceContactAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.UpdateServiceAttorney(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateSubsequentFilingParticipant(UpdateEFileTexasFilingEnvelopeSubsequentFilingParticipantAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.UpdateSubsequentFilingParticipant(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SubmitEnvelope(int id)
        {
            var request = new SubmitEFileTexasFilingEnvelopeAngular.Request
            {
                Id = id.ToString()
            };
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.SubmitEnvelope(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateServiceType(UpdateEFileTexasFilingEnvelopeServiceTypeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.UpdateServiceType(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert AddServiceContact(AddCustomServiceContactAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingEnvelopesController, Alert>(c => c.AddServiceContact(request));
            result.VerifySuccess();
            return result;
        }

    }
}
