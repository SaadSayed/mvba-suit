using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyCourts
{
    [TestFixture]
    public class When_asked_to_Create_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            var model = new BankruptcyCourtModel();

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyCourtsControllerWrapper.Create(model));
        }
    }
}