using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private OfficeReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.OfficesReactController>(c => c.Create(null));
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousOfficesReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.Name = null;

            SubcutaneousOfficesReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_OfficeType__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.OfficeType = null;

            SubcutaneousOfficesReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.Name += "x";

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.Name.ShouldBeEqualTo(_saved.Name);
        }


        [Test][Retry(2)]
        public void Given_OfficeType_is_changed__should_populate_the_model()
        {
            var temp = new OfficeReactModel();
            Common.SetRequiredFields(temp);
            _saved.OfficeType = temp.OfficeType;

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.OfficeType.Description.ShouldBeEqualTo(_saved.OfficeType.Description);
            updateResult.OfficeType.Key.ShouldBeEqualTo(_saved.OfficeType.Key);
        }


        [Test][Retry(2)]
        public void Given_Comment_is_changed__should_populate_the_model()
        {
            _saved.Comment = "woo hoo";

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.Comment.ShouldBeEqualTo(_saved.Comment);
        }

        [Test][Retry(2)]
        public void Given_Phone_is_changed__should_populate_the_model()
        {
            _saved.PhoneNumber = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.PhoneNumber.ShouldBeEqualToPhone(_saved.PhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_Fax_is_changed__should_populate_the_model()
        {
            _saved.FaxNumber = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.FaxNumber.ShouldBeEqualToPhone(_saved.FaxNumber);
        }

        [Test][Retry(2)]
        public void Given_AlternatePhone_is_changed__should_populate_the_model()
        {
            _saved.AlternatePhoneNumber = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.AlternatePhoneNumber.ShouldBeEqualToPhone(_saved.AlternatePhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_MailingAddress_is_changed__should_populate_the_model()
        {
            _saved.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.MailingAddress.ShouldBeEqualToAddress(_saved.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_ShippingAddress_is_changed__should_populate_the_model()
        {
            _saved.ShippingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.ShippingAddress.ShouldBeEqualToAddress(_saved.ShippingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.Key.ShouldBeEqualTo(_saved.Key);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var updateResult = SubcutaneousOfficesReactControllerWrapper.Update(_saved);
            updateResult.Id.ShouldBeEqualTo(_saved.Id);
        }
    }
}