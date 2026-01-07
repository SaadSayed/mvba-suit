using System;
using System.Linq;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousTractControllerWrapper
    {

        public static NonMvbaClientTractAngularModel AddNonMvbaClientTaxes(NonMvbaClientTractAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<AddNonMvbaClientTaxesToTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, NonMvbaClientTractAngularModel>(c => c.AddNonMvbaClientTaxes(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static PriorSaleAngularModel AddPriorSale(PriorSaleAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<AddPriorSaleToTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, PriorSaleAngularModel>(c => c.AddPriorSale(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static Alert Deactivate(string tractId, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeactivateSuitCaseTractAngular.Request
            {
                Id = tractId
            };
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert Delete(string tractId, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteTractByIdAngular.Request
            {
                Id = tractId 
            };
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static SuitCaseTractModel3 New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, SuitCaseTractModel3>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseTractModel3 PopulateTract(PopulateTractFromBatchPropertyAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, SuitCaseTractModel3>(c => c.PopulateTract(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertySearchRequestAngularModel CaseJurisdictions(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, PropertySearchRequestAngularModel>(c => c.CaseJurisdictions(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert CreateTracts(CreateSuitCaseTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, Alert>(c => c.CreateTracts(request));
            result.VerifySuccess();
            return result;
        }

        public static NonMvbaClientTractAngularModel DeleteNonMvbaClient(ModelWithIntId model)
        {
            var request = model.MapToRequest<DeleteNonMvbaClientTaxesFromTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, NonMvbaClientTractAngularModel>(c => c.DeleteNonMvbaClient(request));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseTractModel3 Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, SuitCaseTractModel3>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(string tractId)
        {
            var model = new ModelWithIntId
            {
                Id = tractId.ToInt32()
            };
            var request = model.MapToRequest<ReactivateSuitCaseTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseTractModel3 Save(SuitCaseTractModel3 model)
        {
            var request = model.MapToRequest<CreateSuitCaseTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, AngularResponseModel<SuitCaseTractModel3>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static SuitCaseTractModel3 Update(SuitCaseTractModel3 model)
        {
            var request = model.MapToRequest<UpdateSuitCaseTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, AngularResponseModel<SuitCaseTractModel3>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static MergeTractsListAngularModel ListCaseAccounts(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, MergeTractsListAngularModel>(c => c.ListCaseAccounts(id));
            result.VerifySuccess();
            return result;
        }

        public static SplitTractListAngularModel ListTractAccounts(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, SplitTractListAngularModel>(c => c.ListTractAccounts(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<TractListItemAngularModel> ListActive(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, ListModel<TractListItemAngularModel>>(c => c.ListActive(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<TractListItemAngularModel> ListInactive(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, ListModel<TractListItemAngularModel>>(c => c.ListInactive(id));
            result.VerifySuccess();
            return result;
        }

        public static MergeTractsModel SelectOptionsForTractsMerge(SelectOptionsForTractsMergeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, MergeTractsModel>(c => c.SelectOptionsForTractsMerge(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Sort(SortSuitTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, Alert>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Order(OrderSuitTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, Alert>(c => c.Order(request));
            result.VerifySuccess();
            return result;
        }

        public static MergeTractsListAngularModel Merge(MergeSuitTractsModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = new MergeSuitTractsAngular.Request
            {
                Id = model.Id,
                ItemIds = model.ItemIds.Select(x=> x.ToString()).ToList(),
                DeedReference = model.DeedReference.SelectedValue,
                LegalDescription = model.LegalDescription.SelectedValue,
                MarketValue = model.MarketValue.SelectedValue.ToString()
            };
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, MergeTractsListAngularModel>(c => c.Merge(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static SplitTractListAngularModel Split(CheckBoxListFormData model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<SplitSuitTractsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractController, SplitTractListAngularModel>(c => c.Split(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}
