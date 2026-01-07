using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousTractPropertyAccountControllerWrapper
    {

        public static AddTaxRecordModel AddTaxRecords(AddTractPropertyAccountTaxRecordsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, AddTaxRecordModel>(c => c.AddTaxRecords(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertySearchRequestAngularModel TractJurisdictions(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, PropertySearchRequestAngularModel>(c => c.TractJurisdictions(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel CalculateTaxes(CalculateTractPropertyAccountTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.CalculateTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertyAccountTotalDueAngularModel CalculateTotalDue(TaxRecordRequestModel model)
        {
            var request = model.MapToRequest<CalculateTractPropertyAccountTotalDueAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, PropertyAccountTotalDueAngularModel>(c => c.CalculateTotalDue(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Deactivate(ModelWithIntId model)
        {
            var request = model.MapToRequest<DeactivateTractPropertyAccountAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Delete(ModelWithIntId model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<DeleteTractPropertyAccountByIdAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(ModelWithIntId model)
        {
            var request = model.MapToRequest<ReactivateTractPropertyAccountAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel Save(BankruptcyPropertyAccountAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateSuitPropertyAccountAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static BankruptcyPropertyAccountAngularModel PopulatePropertyAccount(PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, BankruptcyPropertyAccountAngularModel>(c => c.PopulatePropertyAccount(request));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyPropertyAccountAngularModel Update(BankruptcyPropertyAccountAngularModel model)
        {
            var request = model.MapToRequest<UpdateSuitPropertyAccountAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static Alert DeleteTaxRecord(TaxRecordRequestModel model)
        {
            var request = model.MapToRequest<DeleteTractTaxRecordByIdAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, Alert>(c => c.DeleteTaxRecord(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteAll(DeleteAllTractPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, Alert>(c => c.DeleteAll(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteForTaxYear(TaxRecordRequestModel model)
        {
            var request = model.MapToRequest<DeleteAllTractPropertyAccountForTaxYearAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractPropertyAccountController, Alert>(c => c.DeleteForTaxYear(request));
            result.VerifySuccess();
            return result;
        }

    }
}
