using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousJurisdictionsReactControllerWrapper
    {
        public static JurisdictionReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsReactController, ReactResponseModel<JurisdictionReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<JurisdictionReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsReactController, ReactResponseListModel<JurisdictionReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static JurisdictionReactModel Update(JurisdictionReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateJurisdictionReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.AppraisalOfficerCourtesyTitleKey = model.AppraisalOfficerCourtesyTitle?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BaseTaxTypeKey = model.BaseTaxType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BranchOfficeKey = model.BranchOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ClientSoftwareKey = model.ClientSoftware?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CollectionOfficerCourtesyTitleKey = model.CollectionOfficerCourtesyTitle?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CountyKey = model.County?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.EntityTypeKey = model.EntityType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.FieldOfficeKey = model.FieldOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.LegalAssistantKey = model.LegalAssistant?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.LetterheadOfficeKey = model.LetterheadOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.PaymentAddressTypeKey = model.PaymentAddressType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SecondaryAttorneyKey = model.SecondaryAttorney?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SigningAttorneyKey = model.SigningAttorney?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SuitContactOfficeKey = model.SuitContactOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.TaxCalcRoundingTypeKey = model.TaxCalcRoundingType?.Key;
            request.DataloadNotificationRecipientKeys = model.DataloadNotificationRecipients.Select(x=>x.Key).ToList();
            request.FilingCountyKeys = model.FilingCounties.Select(x=>x.Key).ToList();
            request.SummaryReportRecipientKeys = model.SummaryReportRecipients.Select(x=>x.Key).ToList();
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsReactController, ReactResponseModel<JurisdictionReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static JurisdictionReactModel Create(JurisdictionReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateJurisdictionReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.AppraisalOfficerCourtesyTitleKey = model.AppraisalOfficerCourtesyTitle?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BaseTaxTypeKey = model.BaseTaxType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BranchOfficeKey = model.BranchOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ClientSoftwareKey = model.ClientSoftware?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CollectionOfficerCourtesyTitleKey = model.CollectionOfficerCourtesyTitle?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CountyKey = model.County?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.EntityTypeKey = model.EntityType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.FieldOfficeKey = model.FieldOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.LegalAssistantKey = model.LegalAssistant?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.LetterheadOfficeKey = model.LetterheadOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.PaymentAddressTypeKey = model.PaymentAddressType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SecondaryAttorneyKey = model.SecondaryAttorney?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SigningAttorneyKey = model.SigningAttorney?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SuitContactOfficeKey = model.SuitContactOffice?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.TaxCalcRoundingTypeKey = model.TaxCalcRoundingType?.Key;
            request.DataloadNotificationRecipientKeys = model.DataloadNotificationRecipients.Select(x => x.Key).ToList();
            request.FilingCountyKeys = model.FilingCounties.Select(x => x.Key).ToList();
            request.SummaryReportRecipientKeys = model.SummaryReportRecipients.Select(x => x.Key).ToList();
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsReactController, ReactResponseModel<JurisdictionReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }


        public static IList<JurisdictionBTotalsBucketPriorityReactModel> UpdateBTotalsPriorities(string jurisdictionKey, IList<string> keysInOrder, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new UpdateBTotalsPrioritiesReact.Request
            {
                Key = jurisdictionKey,
                SortOrder = keysInOrder
            };

            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsReactController, ReactResponseListModel<JurisdictionBTotalsBucketPriorityReactModel>>(c => c.UpdateBTotalsPriorities(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

    }
}
