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
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonServicePartiesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            model.Id = "x";
            SubcutaneousCommonServicePartiesReactControllerWrapper.Update(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_Description_is_changed__should_return_a_success_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.Description += "x";

            var updated = SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult);
            updated.Description.ShouldBeEqualTo(createResult.Description);
        }

        [Test][Retry(2)]
        public void Given_Description_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.Description = new string('x', CommonServicePartyMap.DescriptionMaxLength + 1);

            SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Description_is_changed_and_only_contains_Spaces__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            createResult.Description = " ";

            SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_Description__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            createResult.Description = "";
            SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult, expectSuccess: false);

        }
        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_Description__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.Description = null;

            SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_invalid_ServicePartyTypeKey__should_return_an_error_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            createResult.ServicePartyType = new KeyAndDescriptionReactModel("x", "");

            SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ServiceAddress()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult);
            updateResult.ServiceAddress.ShouldBeEqualToAddress(model.ServiceAddress);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult);
            updateResult.CanDownloadLabel.ShouldBeTrue(); // because there's an address
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ServicePartyType()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(model.ServicePartyType.Key));
            updateResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            updateResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ServiceParty()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            createResult.ServiceParty = "Bob";

            var updateResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult);
            updateResult.ServiceParty.ShouldBeEqualTo(createResult.ServiceParty);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
        }
    }
}