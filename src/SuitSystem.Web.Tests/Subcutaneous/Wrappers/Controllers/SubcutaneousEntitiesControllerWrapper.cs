using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEntitiesControllerWrapper
    {

        public static ListModel<EntityListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesController, ListModel<EntityListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static EntityAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesController, EntityAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static EntityAngularModel Update(EntityAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateEntityAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesController, AngularResponseModel<EntityAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static EntityAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesController, EntityAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static EntityAngularModel Save(EntityAngularModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateEntityAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesController, AngularResponseModel<EntityAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
    }
}
