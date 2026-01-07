
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyClaimantsReactControllerWrapper
    {

        public static BankruptcyClaimantReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, ReactResponseModel<BankruptcyClaimantReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static IList<BankruptcyClaimantReactModel> CreateMultiple(CreateMultipleBankruptcyClaimantsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, ReactResponseListModel<BankruptcyClaimantReactModel>>(c => c.CreateMultiple(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

        public static BankruptcyClaimantReactModel Update(BankruptcyClaimantReactModel model, string comment = null, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateBankruptcyClaimantReact.Request>();
            request.ClientNoticeStatusKey = model.ClientNoticeStatus.Key;
            request.Comment = comment;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, ReactResponseModel<BankruptcyClaimantReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = new DeleteSelectedBankruptcyClaimantsReact.Request();
            request.ClaimantIds.Add(id);
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static Alert SetIsActive(ChangeBankruptcyClaimantIsActive.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, Alert>(c => c.SetIsActive(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }
        public static IList<ListItem> GetClaimantJurisdictionsForCounties(GetBankruptcyClaimantJurisdictionsForCountiesReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, ListModel>(c => c.GetClaimantJurisdictionsForCounties(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Values;
        }

        public static IList<JurisdictionReactModel> GetPotentialClaimantJurisdictionsForBankruptcy(string bankruptcyCaseId, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, ReactResponseListModel<JurisdictionReactModel>>(c => c.GetPotentialClaimantJurisdictionsForBankruptcy(bankruptcyCaseId));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }
        
        public static IList<BankruptcyClaimantReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimantsReactController, ReactResponseListModel<BankruptcyClaimantReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

    }
}
