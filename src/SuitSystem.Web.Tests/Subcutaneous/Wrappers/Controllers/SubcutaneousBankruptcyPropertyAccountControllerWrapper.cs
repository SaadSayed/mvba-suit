using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyPropertyAccountControllerWrapper
    {
        public static BankruptcyPropertyAccountAngularModel New(string bankruptcyTractId)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.New(bankruptcyTractId));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel Save(BankruptcyPropertyAccountAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateBankruptcyPropertyAccountAngular.Request>();
            request.JurisdictionKey = model.Jurisdiction?.SelectedValue?.Key ?? "";
            request.PropertyTypeKey = model.PropertyType?.SelectedValue?.Key;

            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static BankruptcyPropertyAccountAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.Edit(id));
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel Update(BankruptcyPropertyAccountAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateBankruptcyPropertyAccountAngular.Request>();
            request.JurisdictionKey = model.Jurisdiction?.SelectedValue?.Key ?? "";
            request.PropertyTypeKey = model.PropertyType?.SelectedValue?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(string id)
        {
            var request = new DeleteBankruptcyPropertyAccountByIdAngular.Request { Id = id };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static AddTaxRecordModel AddTaxRecords(AddSuitTractTaxRecordsToBankruptcyPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, AddTaxRecordModel>(c => c.AddTaxRecords(request));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel PopulatePropertyAccount(PopulateBankruptcyPropertyAccountFromBatchPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.PopulatePropertyAccount(request));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel CalculateTaxes(CalculateBankruptcyPropertyAccountTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.CalculateTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertyAccountTotalDueAngularModel CalculateTotalDue(CalculateBankruptcyPropertyAccountTotalDueAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, PropertyAccountTotalDueAngularModel>(c => c.CalculateTotalDue(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Deactivate(DeactivateBankruptcyPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(ReactivateBankruptcyPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteTaxRecord(DeleteBankruptcyPropertyAccountTaxRecordAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, Alert>(c => c.DeleteTaxRecord(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteAll(DeleteAllBankruptcyPropertyAccountTaxRecordsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, Alert>(c => c.DeleteAll(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteForTaxYear(DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, Alert>(c => c.DeleteForTaxYear(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveEstimatedTaxes(CreateBankruptcyPropertyAccountEstimatedTaxesAngular.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPropertyAccountController, Alert>(c => c.SaveEstimatedTaxes(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

    }
}
