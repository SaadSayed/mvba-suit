using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousAddressControllerWrapper
    {
        public static AngularUsAddressModel AccumailAddress(GetAccumailedAddressForAngular.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AddressController, AngularUsAddressModel>(c => c.AccumailAddress(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }
        public static ReactAccumailAddressResponseModel Accumail(GetAccumailedAddressForReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AddressController, ReactResponseModel<ReactAccumailAddressResponseModel>>(c => c.Accumail(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
        public static KeyValueList GetStatesForCountry(GetStatesForCountryAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AddressController, KeyValueList>(c => c.GetStatesForCountry(request));
            result.VerifySuccess();
            return result;
        }
        public static DropDownListModel<DropDownListItemModel> GetStateDropDownForCountry(GetStateDropDownListForCountryAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AddressController, DropDownListModel<DropDownListItemModel>>(c => c.GetStateDropDownForCountry(request));
            return result;
        }
    }
}