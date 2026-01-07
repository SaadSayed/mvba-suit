using System.Linq;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
	public static class SubcutaneousLegalDocumentsControllerWrapper
	{
		public static LegalDocumentAngularModel New()
		{
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsController, LegalDocumentAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
		}

        public static LegalDocumentAngularModel Save(LegalDocumentAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<CreateLegalDocumentAngular.Request>();
			request.DocumentTypeKey = model.DocumentType?.SelectedValue?.Key ?? "";
			request.SelectedFilingTypeKeys = model.FilingTypes.Where(x => x.Selected).Select(x=>x.Key).ToList();

            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsController, AngularResponseModel<LegalDocumentAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

        public static LegalDocumentAngularModel Edit(string id)
		{
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsController, LegalDocumentAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
		}

		public static LegalDocumentAngularModel Update(LegalDocumentAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<UpdateLegalDocumentAngular.Request>();
			request.DocumentTypeKey = model.DocumentType?.SelectedValue?.Key ?? "";
			request.SelectedFilingTypeKeys = model.FilingTypes.Where(x => x.Selected).Select(x => x.Key).ToList();

            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsController, AngularResponseModel<LegalDocumentAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

		public static Alert Delete(string id)
		{
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
		}

        public static Alert NormalizeDisplayOrderNumbers(NormalizeLegalDocumentDisplayOrderNumbersAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsController, Alert>(c => c.NormalizeDisplayOrderNumbers(request));
            result.VerifySuccess();
            return result;
        }


        public static ListModel<LegalDocumentListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsController, ListModel<LegalDocumentListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static LegalDocumentConfigureModel ConfigureFilingCodes(string id, EFileTexasFilingType filingType)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var result = mediator.Send(new ConfigureLegalDocumentFilingCodesAngular.Request(id, filingType.Key)).Result;
            result.VerifySuccess();
            return result;
        }
    }
}
