using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.BankruptcyCourts
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private BankruptcyCourtModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Create(null));
            var model = new BankruptcyCourtModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCourtsControllerWrapper.Create(model);
            model.Id = saveResult.Id;
            _saved = model;
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyCourtsController>(c => c.Update(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyCourtsControllerWrapper.Update(_saved));
        }
    }
}