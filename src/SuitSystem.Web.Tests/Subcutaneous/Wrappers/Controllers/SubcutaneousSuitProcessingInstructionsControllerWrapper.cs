using SuitSystem.Core.Web.Models;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSuitProcessingInstructionsControllerWrapper
    {

        public static SuitProcessingInstructionAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitProcessingInstructionsController, SuitProcessingInstructionAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitProcessingInstructionAngularModel List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SuitProcessingInstructionsController, SuitProcessingInstructionAngularModel>(c => c.List());
            result.VerifySuccess();
            return result;
        }

    }
}
