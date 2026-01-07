using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Clerks
{
    [TestFixture]
    public class When_asked_to_Create_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Create(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousClerksControllerWrapper.Create(model));
        }
    }
}