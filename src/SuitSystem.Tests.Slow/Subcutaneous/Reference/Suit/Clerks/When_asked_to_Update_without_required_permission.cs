using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Clerks
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private ClerkModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Create(null));
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousClerksControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousClerksControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}