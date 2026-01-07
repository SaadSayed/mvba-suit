using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_Angular
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private LawOfficerAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Save(null));
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousLawOfficersControllerWrapper.Save(model);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLawOfficersControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}