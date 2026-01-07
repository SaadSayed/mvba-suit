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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonClaimsAgentsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);

            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.AgentName.ShouldNotBeNull();
            saved.AgentName.ShouldBeEqualTo(model.AgentName);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Website__should_populate_the_model()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.Website = "https://www.mvbalaw.com";

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);

            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.Website.ShouldNotBeNull();
            saved.Website.ShouldBeEqualTo(model.Website);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Phone__should_populate_the_model()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel { Number = "5125551212", Extension = "1234" };

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);

            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.Phone.ShouldBeEqualToPhone(model.Phone);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_MailingAddress__should_populate_the_model()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);

            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.MailingAddress.ShouldNotBeNull();
            saved.MailingAddress.ShouldBeEqualToAddress(model.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_printable_MailingAddress__should_set_CanDownloadLabel_in_the_model()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_unprintable_MailingAddress__should_unset_CanDownloadLabel_in_the_model()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "",
                City = "Round Rock",
                // ReSharper disable once AssignNullToNotNullAttribute
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1111"
            };

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.CanDownloadLabel.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_ShippingAddress__should_populate_the_model()
        {
            var model = new CommonClaimsAgentReactModel();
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

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);

            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.ShippingAddress.ShouldNotBeNull();
            saved.ShippingAddress.ShouldBeEqualToAddress(model.ShippingAddress);
        }

        [Test][Retry(2)]
        public void Should_populate_Id_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.Id.ShouldBeEqualTo(saveResult.Id);
        }


        [Test][Retry(2)]
        public void Should_populate_Inactive_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            var saved = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Get(saveResult.Id);
            saved.Inactive.ShouldBeEqualTo(false);
        }
    }
}