using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper
    {

        public static BankruptcyPropertyAccountReactModel CalculateTaxes(CalculateBankruptcyPropertyAccountTaxesReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<BankruptcyPropertyAccountReactModel>>(c => c.CalculateTaxes(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static PropertyAccountTotalDueReactModel CalculateTotalDue(CalculateBankruptcyPropertyAccountTotalDueReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<PropertyAccountTotalDueReactModel>>(c => c.CalculateTotalDue(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert Delete(DeleteSelectedBankruptcyPropertyAccountsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert SetIsActive(ChangeBankruptcyPropertyAccountIsActive.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, Alert>(c => c.SetIsActive(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static BankruptcyPropertyAccountReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<BankruptcyPropertyAccountReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyPropertyAccountReactModel Create(CreateBankruptcyPropertyAccountReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<BankruptcyPropertyAccountReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyPropertyAccountReactModel Update(BankruptcyPropertyAccountReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateBankruptcyPropertyAccountReact.Request>();
            request.JurisdictionKey = model.Jurisdiction.Key;
            request.PropertyTypeKey = model.PropertyType.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<BankruptcyPropertyAccountReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert DeleteTaxRecord(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, Alert>(c => c.DeleteTaxRecord(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert DeleteAllTaxRecords(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, Alert>(c => c.DeleteAllTaxRecords(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert DeleteTaxRecordsForTaxYear(DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, Alert>(c => c.DeleteTaxRecordsForTaxYear(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static BankruptcyPropertyAccountReactModel CreateEstimatedTaxRecords(CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<BankruptcyPropertyAccountReactModel>>(c => c.CreateEstimatedTaxRecords(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyPropertyAccountReactModel CreateTaxRecords(CreateBankruptcyPropertyAccountTaxRecordsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<BankruptcyPropertyAccountReactModel>>(c => c.CreateTaxRecords(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyPropertyAccountReactModel UpdateTaxRecords(UpdateBankruptcyPropertyAccountTaxRecordsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseModel<BankruptcyPropertyAccountReactModel>>(c => c.UpdateTaxRecords(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
        
        public static IList<BankruptcyPropertyAccountReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseListModel<BankruptcyPropertyAccountReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

        public static IList<BankruptcyPropertyAccountReactModel> CreateMultiple(CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountsReactController, ReactResponseListModel<BankruptcyPropertyAccountReactModel>>(c => c.CreateMultiple(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

    }
}
