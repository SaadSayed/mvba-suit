using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyParticipantsReactControllerWrapper
    {

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = new DeleteSelectedBankruptcyParticipantsReact.Request();
            request.ParticipantIds.Add(id);
            
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyParticipantsReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static BankruptcyParticipantReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyParticipantsReactController, ReactResponseModel<BankruptcyParticipantReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static BankruptcyParticipantReactModel Create(CreateBankruptcyParticipantReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyParticipantsReactController, ReactResponseModel<BankruptcyParticipantReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyParticipantReactModel Update(BankruptcyParticipantReactModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateBankruptcyParticipantReact.Request>();
            request.ParticipantType = model.ParticipantType.Key;
            request.ServiceTypeKey = model.ServiceType.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyParticipantsReactController, ReactResponseModel<BankruptcyParticipantReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static IList<BankruptcyParticipantReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyParticipantsReactController, ReactResponseListModel<BankruptcyParticipantReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

    }
}
