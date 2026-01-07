using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.OfficesController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousOfficesControllerWrapper.Save(model);

            var saved = SubcutaneousOfficesControllerWrapper.Edit(saveResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(model.Name);
            saved.OfficeType.SelectedValue?.Key.ShouldBeEqualTo(model.OfficeType.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_MailingAddress__should_populate_the_model()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.MailingAddress = new AngularUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                },
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saved = SubcutaneousOfficesControllerWrapper.Save(model);
            saved.MailingAddress.ShouldBeEqualToAddress(model.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_ShippingAddress__should_populate_the_model()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.ShippingAddress = new AngularUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new SemanticDropDownListModel
                {
                    SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas)
                },
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saved = SubcutaneousOfficesControllerWrapper.Save(model);
            saved.ShippingAddress.ShouldBeEqualToAddress(model.ShippingAddress);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_PhoneNumber__should_populate_the_model()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.PhoneNumber = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousOfficesControllerWrapper.Save(model);
            saved.PhoneNumber.ShouldBeEqualToPhone(model.PhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_FaxNumber__should_populate_the_model()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.FaxNumber = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousOfficesControllerWrapper.Save(model);
            saved.FaxNumber.ShouldBeEqualToPhone(model.FaxNumber);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_AlternatePhoneNumber__should_populate_the_model()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.AlternatePhoneNumber = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var saved = SubcutaneousOfficesControllerWrapper.Save(model);
            saved.AlternatePhoneNumber.ShouldBeEqualToPhone(model.AlternatePhoneNumber);
        }


        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Comments__should_populate_the_model()
        {
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.Comment = "am";

            var saved = SubcutaneousOfficesControllerWrapper.Save(model);
            saved.Comment.ShouldNotBeNull();
            saved.Comment.ShouldBeEqualTo(model.Comment);
        }

    }
}