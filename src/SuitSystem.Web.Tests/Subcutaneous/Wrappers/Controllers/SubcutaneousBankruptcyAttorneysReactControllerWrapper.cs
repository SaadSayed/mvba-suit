using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyAttorneysReactControllerWrapper
    {
        public static Alert ConvertUncertainAttorneyToParticipant(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysReactController, Alert>(c => c.ConvertUncertainAttorneyToParticipant(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert MarkUncertainAttorneyAsValid(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysReactController, Alert>(c => c.MarkUncertainAttorneyAsValid(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static BankruptcyAttorneyReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysReactController, ReactResponseModel<BankruptcyAttorneyReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyAttorneyReactModel Create(CreateBankruptcyAttorneyReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysReactController, ReactResponseModel<BankruptcyAttorneyReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyAttorneyReactModel Update(BankruptcyAttorneyReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateBankruptcyAttorneyReact.Request>();
            request.Address = model.ContactDetails.Address.MapToRequest<RequestUsAddressModel>();
            // ReSharper disable once PossibleNullReferenceException
            request.Address.StateKey = model.ContactDetails.Address.State.Key;
            request.Email = model.ContactDetails.Email;
            request.Fax = model.ContactDetails.Fax.MapToRequest<RequestPhoneModel>();
            request.Phone = model.ContactDetails.Phone.MapToRequest<RequestPhoneModel>();
            request.FirmName = model.ContactDetails.FirmName;
            request.Name = model.ContactDetails.Name;
            request.ServiceTypeKey = model.ServiceType.Key.EmptyToNull();

            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysReactController, ReactResponseModel<BankruptcyAttorneyReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = new DeleteSelectedBankruptcyAttorneysReact.Request();
            request.BankruptcyAttorneyIds.Add(id);
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }


        public static IList<BankruptcyAttorneyReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysReactController, ReactResponseListModel<BankruptcyAttorneyReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

    }
}
