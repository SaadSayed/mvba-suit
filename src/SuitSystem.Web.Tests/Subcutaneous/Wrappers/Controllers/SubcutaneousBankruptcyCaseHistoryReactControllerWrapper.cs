using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyCaseHistoryReactControllerWrapper
    {

        public static IList<BankruptcyHistoryEventReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryReactController, ReactResponseListModel<BankruptcyHistoryEventReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

        public static Alert DeleteComment(string eventId, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteBankruptcyCaseHistoryCommentReact.Request
            {
                EventId = eventId
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryReactController, Alert>(c => c.DeleteComment(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static BankruptcyHistoryEventReactModel CreateComment(CreateBankruptcyCaseHistoryCommentReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryReactController, ReactResponseModel<BankruptcyHistoryEventReactModel>>(c => c.CreateComment(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
        
        public static BankruptcyHistoryEventReactModel UpdateComment(BankruptcyHistoryEventReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new UpdateBankruptcyCaseHistoryCommentReact.Request
            {
                Comment = model.Comment,
                EventId = model.Id
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryReactController, ReactResponseModel<BankruptcyHistoryEventReactModel>>(c => c.UpdateComment(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }


        public static BankruptcyHistoryEventReactModel GetComment(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryReactController, ReactResponseModel<BankruptcyHistoryEventReactModel>>(c => c.GetComment(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}
