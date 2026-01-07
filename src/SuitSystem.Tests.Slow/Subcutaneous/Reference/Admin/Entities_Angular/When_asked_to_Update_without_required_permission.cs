using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_Angular
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private EntityAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesController>(c => c.New());
            var model = SubcutaneousEntitiesControllerWrapper.New();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousEntitiesControllerWrapper.Save(model);
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.EntitiesController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousEntitiesControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}