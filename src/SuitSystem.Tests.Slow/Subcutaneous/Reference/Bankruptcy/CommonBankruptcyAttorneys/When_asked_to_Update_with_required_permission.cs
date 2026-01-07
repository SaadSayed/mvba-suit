using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyAttorneys
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonBankruptcyAttorneyModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyAttorneysController>(c => c.Create(null));
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            _saved.Id.ShouldNotBeNullOrEmpty();
            _saved.Id.ShouldNotBeEqualTo(9.ToString());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            _saved.Name = "";

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.Name += "x";

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(_saved.Name);
        }


        [Test][Retry(2)]
        public void Given_FirmName_is_changed__should_populate_the_model()
        {
            _saved.FirmName = "am";

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.FirmName.ShouldBeEqualTo(_saved.FirmName);
        }


        [Test][Retry(2)]
        public void Given_Email_is_changed__should_populate_the_model()
        {
            _saved.Email = "a@b.com";

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.Email.ShouldBeEqualTo(_saved.Email);
        }

        [Test][Retry(2)]
        public void Given_Phone_is_changed__should_populate_the_model()
        {
            _saved.Phone = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.Phone.ShouldNotBeNull();
            updated.Phone.ShouldBeEqualToPhone(_saved.Phone);
        }

        [Test][Retry(2)]
        public void Given_Fax_is_changed__should_populate_the_model()
        {
            _saved.Fax = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.Fax.ShouldNotBeNull();
            updated.Fax.ShouldBeEqualToPhone(_saved.Fax);
        }

        [Test][Retry(2)]
        public void Given_Address_is_changed__should_populate_the_model()
        {
            _saved.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.Address.ShouldNotBeNull();
            updated.Address.ShouldBeEqualToAddress(_saved.Address);
        }

        [Test][Retry(2)]
        public void Given_printable_Address__should_set_CanDownloadLabel_in_the_Result()
        {
            _saved.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_unprintable_Address__should_unset_CanDownloadLabel_in_the_Result()
        {
            _saved.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updated = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            updated.CanDownloadLabel.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Name = new string('x', CommonBankruptcyAttorneyMap.NameMaxLength + 1);

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_FirmName_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.FirmName = new string('x', CommonBankruptcyAttorneyMap.FirmNameMaxLength + 1);

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Email_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Email = new string('x', CommonBankruptcyAttorneyMap.EmailMaxLength + 1);

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Should_populate_Id_in_the_result()
        {
            var result = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Update(_saved);
            result.Id.ShouldBeEqualTo(_saved.Id);
        }
    }
}