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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.OfficesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);

            var saved = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(model.Name);
        }
        [Test][Retry(2)]
        public void Given_success__should_populate_OfficeType()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);

            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.OfficeType.Key.ShouldBeEqualTo(model.OfficeType.Key);
            getResult.OfficeType.Description.ShouldBeEqualTo(model.OfficeType.Description);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_MailingAddress__should_populate_the_model()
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
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.MailingAddress.ShouldBeEqualToAddress(model.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_ShippingAddress__should_populate_the_model()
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
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.ShippingAddress.ShouldBeEqualToAddress(model.ShippingAddress);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_PhoneNumber__should_populate_the_model()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.PhoneNumber = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.PhoneNumber.ShouldBeEqualToPhone(model.PhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_FaxNumber__should_populate_the_model()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.FaxNumber = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.FaxNumber.ShouldBeEqualToPhone(model.FaxNumber);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_AlternatePhoneNumber__should_populate_the_model()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.AlternatePhoneNumber = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.AlternatePhoneNumber.ShouldBeEqualToPhone(model.AlternatePhoneNumber);
        }


        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Comments__should_populate_the_model()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);
            model.Comment = "am";

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.Comment.ShouldBeEqualTo(model.Comment);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Key()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.Key.ShouldBeEqualTo(createResult.Key);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new OfficeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousOfficesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousOfficesReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }

    }
}