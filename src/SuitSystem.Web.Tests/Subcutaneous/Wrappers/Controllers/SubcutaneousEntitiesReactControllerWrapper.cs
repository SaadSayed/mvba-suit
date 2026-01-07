using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEntitiesReactControllerWrapper
    {

        public static ReactResponseListModel<EntityReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesReactController, ReactResponseListModel<EntityReactModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static EntityReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesReactController, ReactResponseModel<EntityReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static EntityReactModel Create(EntityReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateEntityReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.JurisdictionKey = model.Jurisdiction?.Key.EmptyToNull();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ContractStatusKey = model.ContractStatus?.Key.EmptyToNull();
            request.ProcessingSequence = request.ProcessingSequence.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesReactController, ReactResponseModel<EntityReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static EntityReactModel Update(EntityReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateEntityReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.JurisdictionKey = model.Jurisdiction?.Key.EmptyToNull();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ContractStatusKey = model.ContractStatus?.Key.EmptyToNull();
            request.ProcessingSequence = request.ProcessingSequence.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<EntitiesReactController, ReactResponseModel<EntityReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}
