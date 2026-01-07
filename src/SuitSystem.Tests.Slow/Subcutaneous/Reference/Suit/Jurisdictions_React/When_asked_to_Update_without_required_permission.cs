using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Jurisdictions_React
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private JurisdictionReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var jurisdiction = TestObjects.AnyJurisdiction;
            _saved = SubcutaneousJurisdictionsReactControllerWrapper.Get(jurisdiction.Key);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.JurisdictionsReactController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousJurisdictionsReactControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}