using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.USTrustees
{
    [TestFixture]
    public class When_asked_to_Create_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            var model = new CreateBankruptcyUSTrusteeReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyUSTrusteesReactController>(c => c.Create(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyUSTrusteesReactControllerWrapper.Create(model));
        }
    }
}