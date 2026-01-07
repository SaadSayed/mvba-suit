using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorneys_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
            attorneyModel.BarNumber.ShouldBeEqualTo(saveResult.BarNumber);
            attorneyModel.Gender.ShouldBeEqualTo(userModel.Gender.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_EmailAddress__should_populate_the_model()
        {

            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.Email = "attorney@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
            attorneyModel.Email.ShouldBeEqualTo(userModel.Email);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_SignatureEmail__should_populate_the_model()
        {

            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.SignatureEmail = "attorney@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
            attorneyModel.SignatureEmail.ShouldBeEqualTo(userModel.SignatureEmail);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsLitigationAttorney_is_true__should_populate_the_model()
        {

            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.IsLitigationAttorney = true;

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
            attorneyModel.IsLitigationAttorney.ShouldBeEqualTo(userModel.IsLitigationAttorney);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsLitigationAttorney_is_false__should_populate_the_model()
        {

            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.IsLitigationAttorney = false;

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
            attorneyModel.IsLitigationAttorney.ShouldBeEqualTo(userModel.IsLitigationAttorney);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_EFileTexasServiceContactGuid__should_populate_the_model()
        {

            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactGuid = Guid.NewGuid().ToString();

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
            attorneyModel.EFileTexasServiceContactGuid.ShouldBeEqualTo(userModel.EFileTexasServiceContactGuid);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_EFileTexasServiceContactEmail__should_populate_the_model()
        {

            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);
            userModel.EFileTexasServiceContactEmail = Guid.NewGuid()+"@mvba.com";

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            var attorneyModel = SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId);
            attorneyModel.EFileTexasServiceContactEmail.ShouldBeEqualTo(userModel.EFileTexasServiceContactEmail);
        }
    }
}