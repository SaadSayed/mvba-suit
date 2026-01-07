using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonDefendants_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = new CommonDefendantReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldNotBeNull();
            getResult.Name.ShouldBeEqualTo(createResult.Name);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousCommonDefendantsReactControllerWrapper.Get("a4", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test]
        [Retry(2)]
        public void Given_Name__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(input.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_Description__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.Description.ShouldBeEqualTo(input.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_DefendantType__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            var expected = new KeyAndDescriptionReactModel(SuitDefendantType.GetFor(input.DefendantType.Key));
            getResult.DefendantType.Key.ShouldBeEqualTo(expected.Key);
            getResult.DefendantType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_Capacity__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            var expected = new KeyAndDescriptionReactModel(Capacity.GetFor(input.Capacity.Key));
            getResult.Capacity.Key.ShouldBeEqualTo(expected.Key);
            getResult.Capacity.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceType__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            var expected = new KeyAndDescriptionReactModel(ServiceType.GetFor(input.ServiceType.Key));
            getResult.ServiceType.Key.ShouldBeEqualTo(expected.Key);
            getResult.ServiceType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_ServicePartyType__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(input.ServicePartyType.Key));
            getResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            getResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_Alias__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.Alias = Guid.NewGuid() + " Alias";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.Alias.ShouldBeEqualTo(input.Alias);
        }

        [Test]
        [Retry(2)]
        public void Given_Information__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.Information = Guid.NewGuid() + " Information";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.Information.ShouldBeEqualTo(input.Information);
        }

        [Test]
        [Retry(2)]
        public void Given_LienReference__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.LienReference = Guid.NewGuid() + " LienReference";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.LienReference.ShouldBeEqualTo(input.LienReference);
        }

        [Test]
        [Retry(2)]
        public void Given_SpecialInstructions__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.SpecialInstructions = Guid.NewGuid() + " SpecialInstructions";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.SpecialInstructions.ShouldBeEqualTo(input.SpecialInstructions);
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceParty__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.ServiceParty = Guid.NewGuid() + " ServiceParty";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.ServiceParty.ShouldBeEqualTo(input.ServiceParty);
        }

        [Test]
        [Retry(2)]
        public void Given_MailingAddress__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.MailingAddress = new ReactGlobalAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "0700",
                Country = new KeyAndDescriptionReactModel(Country.UnitedStates)
            };

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.MailingAddress.ShouldBeEqualToAddress(input.MailingAddress);
            getResult.CanDownloadLabel.ShouldBeTrue();
            getResult.HasMailingAddress.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceAddress__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.ServiceAddress = new ReactGlobalAddressModelWithCounty
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "0700",
                Country = new KeyAndDescriptionReactModel(Country.UnitedStates),
                CountyName = "Williamson"
            };

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.ServiceAddress.ShouldBeEqualToAddress(input.ServiceAddress);
            getResult.CanDownloadLabel.ShouldBeTrue();
            getResult.HasMailingAddress.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_BusinessIncorporationState__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.BusinessIncorporationState = new KeyAndDescriptionReactModel(State.Texas);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.BusinessIncorporationState.Key.ShouldBeEqualTo(input.BusinessIncorporationState.Key);
            getResult.BusinessIncorporationState.Description.ShouldBeEqualTo(input.BusinessIncorporationState.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_BusinessStatus__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            var businessStatusTypes = SubcutaneousListsControllerWrapper.GetBusinessStatusTypes();
            var selectedBusinessStatusType = businessStatusTypes[new Random().Next(businessStatusTypes.Count)];
            input.BusinessStatus = selectedBusinessStatusType;

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.BusinessStatus.Key.ShouldBeEqualTo(input.BusinessStatus.Key);
            getResult.BusinessStatus.Description.ShouldBeEqualTo(input.BusinessStatus.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_CommonServiceParty__success__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var commonServicePartyReactModel = new CommonServicePartyReactModel();
            CommonServiceParties_React.Common.SetRequiredFields(commonServicePartyReactModel);
            var commonServicePartyCreateResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(commonServicePartyReactModel);
            var commonServiceParty = IoCUtility.GetInstance<IMediator>().GetCommonServiceParty(commonServicePartyCreateResult.Id);
            input.CommonServiceParty = new KeyAndDescriptionReactModel(commonServiceParty);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.CommonServiceParty.Key.ShouldBeEqualTo(input.CommonServiceParty.Key);
            getResult.CommonServiceParty.Description.ShouldBeEqualTo(input.CommonServiceParty.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_Phone__success__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Phone = new ReactPhoneModel("512 555 1212", "332");
            var expected = new ReactPhoneModel("5125551212", "332");

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.Phone.ShouldBeEqualToPhone(expected);
        }
        [Test]
        [Retry(2)]
        public void Given_SecretaryOfStateType__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            var secretaryOfStateTypes = SubcutaneousListsControllerWrapper.GetSecretaryOfStateTypes();
            var secretaryOfStateType = secretaryOfStateTypes[new Random().Next(secretaryOfStateTypes.Count)];
            input.SecretaryOfStateType = new KeyAndDescriptionReactModel(SecretaryOfStateType.GetFor(secretaryOfStateType.Key));

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.SecretaryOfStateType.Key.ShouldBeEqualTo(input.SecretaryOfStateType.Key);
            getResult.SecretaryOfStateType.Description.ShouldBeEqualTo(input.SecretaryOfStateType.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_CommonServiceParty__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var getResult = SubcutaneousCommonDefendantsReactControllerWrapper.Get(createResult.Id);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(input.ServicePartyType.Key));
            getResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            getResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}