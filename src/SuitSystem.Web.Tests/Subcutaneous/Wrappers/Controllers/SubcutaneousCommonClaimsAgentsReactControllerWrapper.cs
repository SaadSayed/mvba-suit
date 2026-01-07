using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommonClaimsAgentsReactControllerWrapper
    {
        public static CommonClaimsAgentReactModel Create(CommonClaimsAgentReactModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateCommonClaimsAgentReact.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonClaimsAgentsReactController, ReactResponseModel<CommonClaimsAgentReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
        
        public static CommonClaimsAgentReactModel Get(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonClaimsAgentsReactController, ReactResponseModel<CommonClaimsAgentReactModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
        }

        public static CommonClaimsAgentReactModel Update(CommonClaimsAgentReactModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateCommonClaimsAgentReact.Request>();
        
            request.Id = model.Id;
            var result = SubcutaneousControllerTools.CallJsonAction<CommonClaimsAgentsReactController, ReactResponseModel<CommonClaimsAgentReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
        
        public static Alert Delete(IList<string> itemIds)
        {
            var request = new MarkMultipleCommonClaimsAgentsAsInactiveByIdReact.Request
            {
                ItemIds = itemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<CommonClaimsAgentsReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }
        
        public static IList<CommonClaimsAgentReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonClaimsAgentsReactController, ReactResponseListModel<CommonClaimsAgentReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

    }
}