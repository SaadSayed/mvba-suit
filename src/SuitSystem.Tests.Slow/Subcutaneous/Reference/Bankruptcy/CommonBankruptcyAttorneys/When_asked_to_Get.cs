using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyAttorneys
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyAttorneysController>(c => c.Create(null));

            base.Before_Each_Test();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);

            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_FirmName__should_populate_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.FirmName = "am";

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.FirmName.ShouldNotBeNull();
            saved.FirmName.ShouldBeEqualTo(model.FirmName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Email__should_populate_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Email = "a@b.com";

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.Email.ShouldNotBeNull();
            saved.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Phone__should_populate_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.Phone.ShouldBeEqualToPhone(model.Phone);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Fax__should_populate_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Fax = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.Fax.ShouldBeEqualToPhone(model.Fax);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Address__should_populate_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.Address.ShouldNotBeNull();
            saved.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_printable_Address__should_set_CanDownloadLabel_in_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_unprintable_Address__should_unset_CanDownloadLabel_in_the_model()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.CanDownloadLabel.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Should_populate_Id_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var saved = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Get(saveResult.Id);
            saved.Id.ShouldBeEqualTo(saveResult.Id);
        }
    }
}