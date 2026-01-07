using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSuitCoPlaintiffsControllerWrapper
    {

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitCoPlaintiffsController, Alert>(c => c.Delete(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static SuitCoPlaintiffModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitCoPlaintiffsController, SuitCoPlaintiffModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitCoPlaintiffModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitCoPlaintiffsController, SuitCoPlaintiffModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitCoPlaintiffModel Save(SuitCoPlaintiffModel model)
        {
            var request = model.MapToRequest<CreateSuitCoPlaintiffAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SuitCoPlaintiffsController, AngularResponseModel<SuitCoPlaintiffModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static SuitCoPlaintiffModel Update(UpdateSuitCoPlaintiffAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitCoPlaintiffsController, AngularResponseModel<SuitCoPlaintiffModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static Alert Sort(NormalizeSuitCoPlaintiffDisplayOrderNumbersAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitCoPlaintiffsController, Alert>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<PartyListItemModel> List(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitCoPlaintiffsController, ListModel<PartyListItemModel>>(c => c.List(id));
            result.VerifySuccess();
            return result;
        }

    }
}
