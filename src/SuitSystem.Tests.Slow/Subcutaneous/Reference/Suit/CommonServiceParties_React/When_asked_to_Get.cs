using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonServiceParties_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonServicePartiesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Description()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Get(createResult.Id);
            getResult.Description.ShouldBeEqualTo(createResult.Description);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousCommonServicePartiesReactControllerWrapper.Get("a4", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceAddress()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);

            var getResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Get(createResult.Id);
            getResult.ServiceAddress.ShouldBeEqualToAddress(model.ServiceAddress);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Get(createResult.Id);
            getResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceParty()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);
            model.ServiceParty = "Bob";

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Get(createResult.Id);
            getResult.ServiceParty.ShouldBeEqualTo(model.ServiceParty);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_ServicePartyType()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Get(createResult.Id);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(model.ServicePartyType.Key));
            getResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            getResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }
    }
}