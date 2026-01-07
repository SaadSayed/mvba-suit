using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.OfficesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new OfficeReactModel();

            SubcutaneousOfficesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Name = null;

            SubcutaneousOfficesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_OfficeType__should_return_an_error_alert()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.OfficeType = null;

            SubcutaneousOfficesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousOfficesReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', OfficeMap.NameMaxLength + 1);

            SubcutaneousOfficesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Comment_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            model.Comment = new string('x', OfficeMap.OfficeCommentMaxLength + 1);

            SubcutaneousOfficesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_AlternatePhoneNumber()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.AlternatePhoneNumber = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.AlternatePhoneNumber.ShouldBeEqualToPhone(model.AlternatePhoneNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_FaxNumber()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.FaxNumber = new ReactPhoneModel { Number = "7375551212", Extension = "124" };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.FaxNumber.ShouldBeEqualToPhone(model.FaxNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PhoneNumber()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.PhoneNumber = new ReactPhoneModel { Number = "7375551111", Extension = "134" };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.PhoneNumber.ShouldBeEqualToPhone(model.PhoneNumber);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_OfficeType()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.OfficeType.Key.ShouldBeEqualTo(model.OfficeType.Key);
            createResult.OfficeType.Description.ShouldBeEqualTo(model.OfficeType.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_MailingAddress()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.MailingAddress.ShouldBeEqualToAddress(model.MailingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ShippingAddress()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.ShippingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.ShippingAddress.ShouldBeEqualToAddress(model.ShippingAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Comment()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.Comment = "ok";

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.Comment.ShouldBeEqualTo(model.Comment);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.Key.ShouldBeEqualTo(Office.CreateKey(model.Name));
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }
    }
}