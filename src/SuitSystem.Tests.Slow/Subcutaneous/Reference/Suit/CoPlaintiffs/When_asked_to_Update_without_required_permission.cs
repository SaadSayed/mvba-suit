using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffs
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonCoPlaintiffModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));
            var model = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCoPlaintiffsControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCoPlaintiffsControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}