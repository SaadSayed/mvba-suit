using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSaleControllerWrapper
    {
        public static SaleListModel2 List(SaleIndexModel model)
        {
            var request = model.MapToRequest<ListSalesAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, SaleListModel2>(c => c.List(request));
            result.VerifySuccess();
            return result;

        }

        public static Alert AddSalesToMyWorkingSets(CheckBoxListFormData model)
        {
            var request = new AddSalesToMyWorkingSetsAngular.Request
            {
                ItemIds = model.ItemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.AddSalesToMyWorkingSets(request));
            result.VerifySuccess();
            return result;
        }

        public static SaleModel2 Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, SaleModel2>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static SaleIndexModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, SaleIndexModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

        public static SaleIndexModel Query(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, SaleIndexModel>(c => c.Query(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(SaleModel2 model)
        {
            var request = model.MapToRequest<UpdateSaleAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteSaleByIdAngular.Request
            {
                Id = id
            };
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static DeputyModel GetDeputy(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, DeputyModel>(c => c.GetDeputy(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert AddTracts(CheckBoxListFormData model)
        {
            var request = model.MapToRequest<AddTractsToSaleAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.AddTracts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveTracts(CheckBoxListFormData model)
        {
            var request = model.MapToRequest<RemoveSaleTractsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.RemoveTracts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ReactivateTracts(CheckBoxListFormData model)
        {
            var request = model.MapToRequest<ReactivateSaleTractsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.ReactivateTracts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ReactivateTract(string id)
        {
            var request = new ReactivateSaleTractAngular.Request
            {
                Id = id
            };
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.ReactivateTract(request));
            result.VerifySuccess();
            return result;
        }

        public static SaleTractModel2 EditSaleTract(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, SaleTractModel2>(c => c.EditSaleTract(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveTract(DeleteModelWithIntId model)
        {
            var request = model.MapToRequest<RemoveSaleTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.RemoveTract(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateSaleTract(SaleTractModel2 model)
        {
            var request = model.MapToRequest<UpdateSaleTractAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.UpdateSaleTract(request));
            result.VerifySuccess();
            return result;
        }

        public static IEnumerable<string> SearchHelp()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, IEnumerable<string>>(c => c.SearchHelp());
            return result;
        }

        public static SaleModel2 ListCases(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, SaleModel2>(c => c.ListCases(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveCases(CheckBoxListFormData model)
        {
            var request = model.MapToRequest<RemoveSaleCasesAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.RemoveCases(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SortCases(NormalizeSaleCaseDisplayOrderNumbersAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.SortCases(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Order(OrderSaleCasesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleController, Alert>(c => c.Order(request));
            result.VerifySuccess();
            return result;
        }

    }
}
