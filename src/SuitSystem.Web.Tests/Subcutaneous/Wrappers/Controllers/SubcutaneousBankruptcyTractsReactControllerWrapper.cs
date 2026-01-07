using System;
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyTractsReactControllerWrapper
    {
        public static BankruptcyTractReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseModel<BankruptcyTractReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyTractReactModel Create(CreateBankruptcyTractReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseModel<BankruptcyTractReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert Delete(DeleteSelectedBankruptcyTractsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert SetIsActive(ChangeBankruptcyTractIsActive.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, Alert>(c => c.SetIsActive(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static IList<TractPropertyAccountListItemReactModel> Split(SplitBankruptcyTractsReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseListModel<TractPropertyAccountListItemReactModel>>(c => c.Split(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }

        public static IList<TractPropertyAccountListItemReactModel> Merge(MergeBankruptcyTractsReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseListModel<TractPropertyAccountListItemReactModel>>(c => c.Merge(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }

        public static BankruptcyTractReactModel Update(BankruptcyTractReactModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateBankruptcyTractReact.Request>();
            request.PropertyTypeKey = model.PropertyType.Key;
            if (!string.IsNullOrEmpty(model.DisplayOrderNumber))
            {
                request.DisplayOrderNumber = model.DisplayOrderNumber.ToInt32();
            }

            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseModel<BankruptcyTractReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static IList<BankruptcyTractReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseListModel<BankruptcyTractReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

        public static Alert NormalizeDisplayOrderNumbers(NormalizeBankruptcyTractDisplayOrderNumbersReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, Alert>(c => c.NormalizeDisplayOrderNumbers(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static IList<BankruptcyTractReactModel> CreateTracts(CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseListModel<BankruptcyTractReactModel>>(c => c.CreateTracts(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }
        
        public static IList<BankruptcyTractReactModel> Order(OrderBankruptcyTractsReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseListModel<BankruptcyTractReactModel>>(c => c.Order(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Items;
        }

        public static ReactResponseListModel<SuitSystem.Core.Models.KeyAndDescriptionReactModel> GetBatchAccountsNotOnBankruptcy(string model, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyTractsReactController, ReactResponseListModel<SuitSystem.Core.Models.KeyAndDescriptionReactModel>>(c => c.GetBatchAccountsNotOnBankruptcy(model));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}
