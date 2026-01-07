using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Claimants
{
    [TestFixture]
    public class When_asked_to_CreateMultiple_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            var model = new CreateMultipleBankruptcyClaimantsReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyClaimantsReactController>(c => c.CreateMultiple(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(model));
        }
    }
}