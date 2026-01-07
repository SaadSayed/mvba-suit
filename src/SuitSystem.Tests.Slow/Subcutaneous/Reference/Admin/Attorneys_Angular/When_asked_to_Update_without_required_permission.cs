using System;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorneys_Angular
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private AttorneyAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactEmail = Guid.NewGuid() + "@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);
            _saved = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.AttorneysController>(c => c.Update(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousAttorneysControllerWrapper.Update(_saved));
        }
    }
}