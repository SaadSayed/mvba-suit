
using System.Collections.Generic;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSuitProcessingInstructionsReactControllerWrapper
    {

        public static SuitSystem.Core.Web.Models.SuitProcessingInstructionReactModel Get(GetSuitProcessingInstructionReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitProcessingInstructionsReactController, ReactResponseModel<SuitSystem.Core.Web.Models.SuitProcessingInstructionReactModel>>(c => c.Get(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<SuitSystem.Core.Web.Models.SuitProcessingInstructionReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitProcessingInstructionsReactController, ReactResponseListModel<SuitSystem.Core.Web.Models.SuitProcessingInstructionReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

    }
}
