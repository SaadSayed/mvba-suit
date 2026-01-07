
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyClaimsAgentsReactControllerWrapper
    {

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = new DeleteSelectedBankruptcyClaimsAgentsReact.Request();
            request.ClaimsAgentIds.Add(id);
            
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimsAgentsReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static BankruptcyParticipantReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimsAgentsReactController, ReactResponseModel<BankruptcyParticipantReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static BankruptcyParticipantReactModel Create(CreateBankruptcyClaimsAgentReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimsAgentsReactController, ReactResponseModel<BankruptcyParticipantReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyParticipantReactModel Update(BankruptcyParticipantReactModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateBankruptcyClaimsAgentReact.Request>();
            request.ServiceTypeKey = model.ServiceType.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimsAgentsReactController, ReactResponseModel<BankruptcyParticipantReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static IList<BankruptcyParticipantReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyClaimsAgentsReactController, ReactResponseListModel<BankruptcyParticipantReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

    }
}
