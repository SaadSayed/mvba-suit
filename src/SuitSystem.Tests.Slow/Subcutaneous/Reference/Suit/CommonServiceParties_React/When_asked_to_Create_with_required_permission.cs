using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonServiceParties_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonServicePartiesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_Description__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            model.Description = "";

            SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model, expectSuccess: false);
        }
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Description__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Description = null;

            SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_invalid_ServicePartyTypeKey__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            model.ServicePartyType = new KeyAndDescriptionReactModel("x","");

            SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_Description_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            model.Description = new string('x', CommonServicePartyMap.DescriptionMaxLength + 1);

            SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Description_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            model.Description = " ";

            SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Description()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.Description.ShouldBeEqualTo(model.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceAddress()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.ServiceAddress.ShouldBeEqualToAddress(model.ServiceAddress);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeTrue(); // because there's an address
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServicePartyType()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(model.ServicePartyType.Key));
            createResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            createResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceParty()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            model.ServiceParty = "Bob";

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.ServiceParty.ShouldBeEqualTo(model.ServiceParty);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }
    }
}