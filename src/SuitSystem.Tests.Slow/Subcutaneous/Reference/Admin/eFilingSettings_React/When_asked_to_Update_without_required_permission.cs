using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.eFilingSettings_React
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private EFileTexasSettingsReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EFileTexasSettingsReactController>(c => c.Update(null));
            var model = SubcutaneousEFileTexasSettingsReactControllerWrapper.Get();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(model);
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.EFileTexasSettingsReactController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousEFileTexasSettingsReactControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}