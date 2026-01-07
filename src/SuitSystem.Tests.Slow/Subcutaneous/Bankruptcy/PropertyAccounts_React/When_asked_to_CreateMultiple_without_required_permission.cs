using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_CreateMultiple_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.CreateMultiple(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request()));
        }
    }
}