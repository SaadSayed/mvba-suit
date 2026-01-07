using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_CreateTracts_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.CreateTracts(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request()));
        }
    }
}