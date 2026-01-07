using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    [TestFixture]
    public class When_asked_to_Save_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_FirstName__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.FirstName = null;

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LastName__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.LastName = null;

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LoginName__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.LoginName = null;

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Office__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Office = null;

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            SubcutaneousUsersControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_FirstName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.FirstName = new string('x', UserMap.FirstNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_LastName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.LastName = new string('x', UserMap.LastNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Initials_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Initials = new string('x', UserMap.InitialsMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_LoginName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.LoginName = new string('x', UserMap.LoginNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_MiddleName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.MiddleName = new string('x', UserMap.MiddleNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_PreferredName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.PreferredName = new string('x', UserMap.PreferredNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasEmail_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.EFileTexasEmail = new string('x', UserMap.EFileTexasEmailMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_NameSuffix_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.NameSuffix = new string('x', UserMap.NameSuffixMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Title_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Title = new string('x', UserMap.TitleMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_BarNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.BarNumber = new string('x', UserMap.BarNumberMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_EFileTexasPassword_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.EFileTexasPassword = new string('x', UserMap.EFileTexasPasswordMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Email_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Email = new string('x', UserMap.EmailMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SignatureName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.SignatureName = new string('x', UserMap.SignatureNameMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SignatureFontLetter_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.SignatureFontLetter = new string('x', UserMap.SignatureFontLetterMaxLength + 1);

            SubcutaneousUsersControllerWrapper.Save(model, expectSuccess: false);
        }
    }
}