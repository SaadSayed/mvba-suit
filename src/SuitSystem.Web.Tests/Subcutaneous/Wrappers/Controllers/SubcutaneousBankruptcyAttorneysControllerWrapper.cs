using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyAttorneysControllerWrapper
    {
        public static BankruptcyAttorneyAngularModel New(string caseId)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, BankruptcyAttorneyAngularModel>(c => c.New(caseId));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyAttorneyAngularModel Save(BankruptcyAttorneyAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.ContactDetails.MapToRequest<CreateBankruptcyAttorneyAngular.Request>();
            request.StatusKey = model.Status?.SelectedKey;
            request.ServiceTypeKey = model.ServiceType?.SelectedValue?.Key;

            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, AngularResponseModel<BankruptcyAttorneyAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static BankruptcyAttorneyAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, BankruptcyAttorneyAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyAttorneyAngularModel Update(BankruptcyAttorneyAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.ContactDetails.MapToRequest<UpdateBankruptcyAttorneyAngular.Request>();
            request.Id = model.Id;
            request.StatusKey = model.Status?.SelectedKey;
            request.ServiceTypeKey = model.ServiceType?.SelectedValue?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, AngularResponseModel<BankruptcyAttorneyAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert ConvertUncertainAttorneyToParticipant(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, Alert>(c => c.ConvertUncertainAttorneyToParticipant(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert MarkUncertainAttorneyAsValid(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, Alert>(c => c.MarkUncertainAttorneyAsValid(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyAttorneyContactAngularModel GetCommonBankruptcyAttorney(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, BankruptcyAttorneyContactAngularModel>(c => c.GetCommonBankruptcyAttorney(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyAttorneyPopulateAngularModel PopulateBankruptcyAttorney(PopulateBankruptcyAttorneyFromCommonBankruptcyAttorneyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyAttorneysController, BankruptcyAttorneyPopulateAngularModel>(c => c.PopulateBankruptcyAttorney(request));
            result.VerifySuccess();
            return result;
        }
    }
}
