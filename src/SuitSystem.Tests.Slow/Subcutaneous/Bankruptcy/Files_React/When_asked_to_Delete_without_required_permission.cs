using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Files_React
{
    [TestFixture]
    public class When_asked_to_Delete_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyFilesReactController>(c => c.Delete(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyFilesReactControllerWrapper.Delete(new DeleteSelectedBankruptcyFilesReact.Request()));
        }
    }
}