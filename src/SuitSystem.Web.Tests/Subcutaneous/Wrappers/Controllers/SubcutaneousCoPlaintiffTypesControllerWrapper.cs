using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCoPlaintiffTypesControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteMultiple(DeleteMultipleCoPlaintiffTypesByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess();
            return result;
        }

        public static CoPlaintiffTypeAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesController, CoPlaintiffTypeAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<CoPlaintiffTypeListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesController, ListModel<CoPlaintiffTypeListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static CoPlaintiffTypeAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesController, CoPlaintiffTypeAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static CoPlaintiffTypeAngularModel Save(CoPlaintiffTypeAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateCoPlaintiffTypeAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesController, AngularResponseModel<CoPlaintiffTypeAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static CoPlaintiffTypeAngularModel Update(CoPlaintiffTypeAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateCoPlaintiffTypeAngular.Request>();
            request.Id = model.Id;
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesController, AngularResponseModel<CoPlaintiffTypeAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
    }
}
