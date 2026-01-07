using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousMassMailControllerWrapper
    {

        public static Alert Generate(GenerateMassMail.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailController, Alert>(c => c.Generate(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert GenerateSample(GenerateMassMailSampleFile.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailController, Alert>(c => c.GenerateSample(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }
    }
}
