using System.Linq;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyTractControllerWrapper
    {
        public static BankruptcyTractAngularModel New(string bankruptcyCaseId)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, BankruptcyTractAngularModel>(c => c.New(bankruptcyCaseId));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyTractAngularModel Save(BankruptcyTractAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateBankruptcyTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, AngularResponseModel<BankruptcyTractAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static BankruptcyTractAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, BankruptcyTractAngularModel>(c => c.Edit(id));
            return result;
        }

        public static BankruptcyTractAngularModel Update(BankruptcyTractAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateBankruptcyTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, AngularResponseModel<BankruptcyTractAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(string id)
        {
            var request = new DeleteBankruptcyTractByIdAngular.Request { Id = id };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Deactivate(DeactivateBankruptcyTractAngular.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static Alert CreateTracts(CreateBankruptcyTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, Alert>(c => c.CreateTracts(request));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyTractAngularModel PopulateTract(PopulateBankruptcyTractFromBatchPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, BankruptcyTractAngularModel>(c => c.PopulateTract(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(string tractId)
        {
            var model = new ReactivateBankruptcyTractAngular.Request
            {
                Id = tractId
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, Alert>(c => c.Reactivate(model));
            result.VerifySuccess();
            return result;
        }

        public static MergeTractsListAngularModel ListCaseAccounts(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, MergeTractsListAngularModel>(c => c.ListCaseAccounts(id));
            result.VerifySuccess();
            return result;
        }

        public static SplitTractListAngularModel ListTractAccounts(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, SplitTractListAngularModel>(c => c.ListTractAccounts(id));
            result.VerifySuccess();
            return result;
        }

        public static MergeTractsModel SelectOptionsForTractsMerge(GetSelectOptionsForBankruptcyTractsMergeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, MergeTractsModel>(c => c.SelectOptionsForTractsMerge(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Sort(SortBankruptcyTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, Alert>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static MergeTractsListAngularModel Merge(MergeTractsModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = new MergeBankruptcyTractsAngular.Request
            {
                Id = model.Id.ToString(),
                ItemIds = model.ItemIds.Select(x=>x.ToString()).ToList(),
                LegalDescription = model.LegalDescription.SelectedValue?.Key
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, MergeTractsListAngularModel>(c => c.Merge(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static Alert Order(OrderBankruptcyTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, Alert>(c => c.Order(request));
            result.VerifySuccess();
            return result;
        }

        public static SplitTractListAngularModel Split(SplitBankruptcyTractsAngular.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, SplitTractListAngularModel>(c => c.Split(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }


        public static ListModel<TractListItemAngularModel> List(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractController, ListModel<TractListItemAngularModel>>(c => c.List(id));
            result.VerifySuccess();
            return result;
        }

    }
}
