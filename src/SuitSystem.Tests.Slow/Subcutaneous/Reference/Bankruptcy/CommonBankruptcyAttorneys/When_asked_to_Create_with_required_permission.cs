using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyAttorneys
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyAttorneysController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CommonBankruptcyAttorneyModel();

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', CommonBankruptcyAttorneyMap.NameMaxLength + 1);

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_FirmName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            model.FirmName = new string('x', CommonBankruptcyAttorneyMap.FirmNameMaxLength + 1);

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Email_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            model.Email = new string('x', CommonBankruptcyAttorneyMap.EmailMaxLength + 1);

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            createResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_printable_Address__should_set_CanDownloadLabel_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_unprintable_Address__should_unset_CanDownloadLabel_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_FirmName__should_populate_the_value_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.FirmName = "MVBA";

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            createResult.FirmName.ShouldNotBeNullOrEmpty();
            createResult.FirmName.ShouldBeEqualTo(model.FirmName);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            createResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Email__should_populate_the_value_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);
            model.Email = "Bob@mvbalaw.com";

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }
    }
}