using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousPlaintiffsControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PlaintiffsController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitCasePartyModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PlaintiffsController, SuitCasePartyModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitCasePartyModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PlaintiffsController, SuitCasePartyModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitCasePartyModel Save(SuitCasePartyModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateSuitCasePartyAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<PlaintiffsController, AngularResponseModel<SuitCasePartyModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Sort(NormalizeSuitCasePlaintiffDisplayOrderNumbersAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PlaintiffsController, Alert>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<PartyListItemModel> List(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PlaintiffsController, ListModel<PartyListItemModel>>(c => c.List(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitCasePartyModel Update(SuitCasePartyModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateSuitCasePartyAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<PlaintiffsController, AngularResponseModel<SuitCasePartyModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
    }
}
