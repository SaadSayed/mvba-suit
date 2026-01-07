using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_SetIsActive_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.SetIsActive(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyTractsReactControllerWrapper.SetIsActive(new ChangeBankruptcyTractIsActive.Request{Id = "6", IsActive = false}));
        }
    }
}