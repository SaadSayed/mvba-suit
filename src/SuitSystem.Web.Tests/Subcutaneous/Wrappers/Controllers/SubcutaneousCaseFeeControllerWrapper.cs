using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCaseFeeControllerWrapper
    {

        public static Alert Delete(string caseFeeId)
        {
            var request = new DeleteCaseFeeByIdAngular.Request { Id = caseFeeId };
            var result = SubcutaneousControllerTools.CallJsonAction<CaseFeeController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static CaseFeeModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseFeeController, CaseFeeModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static CaseFeeDetailsRequest GetCaseFeeDetails(GetCaseFeeDetailsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseFeeController, CaseFeeDetailsRequest>(c => c.GetCaseFeeDetails(request));
            result.VerifySuccess();
            return result;
        }

        public static CaseFeeModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseFeeController, CaseFeeModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static CaseFeeModel Save(CreateCaseFeeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseFeeController, AngularResponseModel<CaseFeeModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static CaseFeeModel Update(UpdateCaseFeeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseFeeController, AngularResponseModel<CaseFeeModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

    }
}
