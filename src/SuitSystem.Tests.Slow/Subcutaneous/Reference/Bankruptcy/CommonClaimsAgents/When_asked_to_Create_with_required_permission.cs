using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonClaimsAgents
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonClaimsAgentsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CommonClaimsAgentReactModel
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                AgentName = null
            };

            SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_AgentName__should_return_an_error_alert()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.AgentName = null;

            SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_AgentName__should_populate_the_value_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.AgentName.ShouldBeEqualTo(model.AgentName);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_MailingAddress__should_populate_the_value_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.MailingAddress.ShouldBeEqualToAddress(model.MailingAddress);
        }

        [Test][Retry(2)]
        public void Given_ShippingAddress__should_populate_the_value_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.ShippingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.ShippingAddress.ShouldBeEqualToAddress(model.ShippingAddress);
        }

        [Test][Retry(2)]
        public void Given_printable_MailingAddress__should_set_CanDownloadLabel_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_unprintable_MailingAddress__should_unset_CanDownloadLabel_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);
            model.MailingAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_Website__should_populate_the_value_in_the_result()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            model.Website = "https://www.mvbalaw.com/foo";

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.Website.ShouldBeEqualTo(model.Website);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            createResult.Inactive.ShouldBeFalse();
        }
    }
}