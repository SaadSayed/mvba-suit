using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_Angular
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private OfficeAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.OfficesController>(c => c.New());
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousOfficesControllerWrapper.Save(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            _saved.Name = null;

            SubcutaneousOfficesControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_OfficeType__should_return_an_error_alert()
        {
            _saved.OfficeType.SelectedValue = null;

            SubcutaneousOfficesControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.Name += "x";

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(_saved.Name);
        }


        [Test][Retry(2)]
        public void Given_OfficeType_is_changed__should_populate_the_model()
        {
            _saved.OfficeType.SelectedValue = GetOfficeTypesDropDownList.GetItem(OfficeType.Main);

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.OfficeType.SelectedValue?.Key.ShouldBeEqualTo(_saved.OfficeType.SelectedValue?.Key);
        }


        [Test][Retry(2)]
        public void Given_Comment_is_changed__should_populate_the_model()
        {
            _saved.Comment = "woo hoo";

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.Comment.ShouldBeEqualTo(_saved.Comment);
        }

        [Test][Retry(2)]
        public void Given_Phone_is_changed__should_populate_the_model()
        {
            _saved.PhoneNumber = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.PhoneNumber.ShouldBeEqualToPhone(_saved.PhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_Fax_is_changed__should_populate_the_model()
        {
            _saved.FaxNumber = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.FaxNumber.ShouldBeEqualToPhone(_saved.FaxNumber);
        }

        [Test][Retry(2)]
        public void Given_AlternatePhone_is_changed__should_populate_the_model()
        {
            _saved.AlternatePhoneNumber = new AngularPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.AlternatePhoneNumber.ShouldBeEqualToPhone(_saved.AlternatePhoneNumber);
        }

        [Test][Retry(2)]
        public void Given_MailingAddress_is_changed__should_populate_the_model()
        {
            _saved.MailingAddress = new AngularUsAddressModel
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

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.MailingAddress.ShouldBeEqualToAddress(_saved.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_ShippingAddress_is_changed__should_populate_the_model()
        {
            _saved.ShippingAddress = new AngularUsAddressModel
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

            var updated = SubcutaneousOfficesControllerWrapper.Update(_saved);
            updated.ShippingAddress.ShouldBeEqualToAddress(_saved.ShippingAddress);
        }
    }
}