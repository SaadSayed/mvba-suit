using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonClaimsAgents
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonClaimsAgentReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonClaimsAgentsReactController>(c => c.Create(null));
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.AgentName = null;

            SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved,  expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.AgentName += "x";

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.AgentName.ShouldBeEqualTo(_saved.AgentName);
        }

        [Test][Retry(2)]
        public void Given_Website_is_changed__should_populate_the_model()
        {
            _saved.Website = "Google.com";

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.Website.ShouldBeEqualTo(_saved.Website);
        }

        [Test][Retry(2)]
        public void Given_Phone_is_changed__should_populate_the_model()
        {
            _saved.Phone = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.Phone.ShouldNotBeNull();
            updated.Phone.ShouldBeEqualToPhone(_saved.Phone);
        }

        [Test][Retry(2)]
        public void Given_MailingAddress_is_changed__should_populate_the_model()
        {
            _saved.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.MailingAddress.ShouldNotBeNull();
            updated.MailingAddress.ShouldBeEqualToAddress(_saved.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_printable_MailingAddress__should_set_CanDownloadLabel_in_the_Result()
        {
            _saved.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_unprintable_MailingAddress__should_unset_CanDownloadLabel_in_the_Result()
        {
            _saved.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.CanDownloadLabel.ShouldBeFalse();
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

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.ShippingAddress.ShouldNotBeNull();
            updated.ShippingAddress.ShouldBeEqualToAddress(_saved.ShippingAddress);
        }

        [Test][Retry(2)]
        public void Given_Inactive_is_changed__should_populate_the_model()
        {
            _saved.Inactive = true;

            var updated = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            updated.Inactive.ShouldBeEqualTo(_saved.Inactive);
        }

        [Test][Retry(2)]
        public void Should_populate_Id_in_the_result()
        {
            var result = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Update(_saved);
            result.Id.ShouldBeEqualTo(_saved.Id);
        }
    }
}