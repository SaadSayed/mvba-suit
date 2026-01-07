using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyCaseReactControllerWrapper
    {
        public static BankruptcyCaseReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseModel<BankruptcyCaseReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyCaseReactModel Create(BankruptcyCaseReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateBankruptcyCaseReact.Request>();
            request.ChapterTypeKey = model.ChapterType.Key.EmptyToNull();
            request.CourtStateKey = model.CourtState.Key.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseModel<BankruptcyCaseReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyCaseReactModel Update(BankruptcyCaseReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateBankruptcyCaseReact.Request>();
            request.AssetTypeKey = model.AssetType.Key.EmptyToNull();
            request.ChapterTypeKey = model.ChapterType.Key.EmptyToNull();
            request.CourtStateKey = model.CourtState.Key.EmptyToNull();
            request.StatusKey = model.Status.Key.EmptyToNull();
            request.SigningAttorneyKey = model.SigningAttorney.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseModel<BankruptcyCaseReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyCaseReactModel PopulateBankruptcyCaseModel(string pacerSummary, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new ConvertPacerTextToBankruptcyCaseReact.Request
            {
                PacerSummary = pacerSummary
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseModel<BankruptcyCaseReactModel>>(c => c.PopulateBankruptcyCaseModel(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, Alert>(c => c.Delete(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }


        public static IList<PropertyAccountInSuitsForBankruptcyReactModel> SearchSuitsForBankruptcyCase(SearchSuitsForBankruptcyCaseReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseListModel<PropertyAccountInSuitsForBankruptcyReactModel>>(c => c.SearchSuitsForBankruptcyCase(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }


        public static Alert AddSuitsToBankruptcyCase(AddSuitsToBankruptcyCaseReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, Alert>(c => c.AddSuitsToBankruptcyCase(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }


        public static Alert RemoveMultipleSuitsFromBankruptcyCase(RemoveMultipleSuitsFromBankruptcyCaseReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, Alert>(c => c.RemoveMultipleSuitsFromBankruptcyCase(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }


        public static CaseTaxDisplayReactModel ShowTaxes(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseModel<CaseTaxDisplayReactModel>>(c => c.ShowTaxes(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }


        public static CaseTaxDisplayReactModel UpdateTaxes(UpdatedBankruptcyTaxesReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseModel<CaseTaxDisplayReactModel>>(c => c.UpdateTaxes(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }


        public static Alert SendLastAction(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, Alert>(c => c.SendLastAction(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }


        public static ReactResponseListModel<SuitSystem.Core.Models.KeyAndDescriptionReactModel> ListLinkedSuits(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseReactController, ReactResponseListModel<SuitSystem.Core.Models.KeyAndDescriptionReactModel>>(c => c.ListLinkedSuits(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }
    }
}
