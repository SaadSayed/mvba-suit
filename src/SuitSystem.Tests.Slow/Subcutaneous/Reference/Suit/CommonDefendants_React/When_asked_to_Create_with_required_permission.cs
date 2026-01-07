using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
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
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Name = "";

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Name = " ";

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Name = new string('x', CommonDefendantMap.NameMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Name__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.Name.ShouldBeEqualTo(input.Name);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Description__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Description = "";

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Description_only_contains_spaces__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Description = " ";

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Description_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Description = new string('x', CommonDefendantMap.DescriptionMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Description__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.Description.ShouldBeEqualTo(input.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_DefendantType__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            // ReSharper disable once AssignNullToNotNullAttribute
            input.DefendantType = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_DefendantType__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var expected = new KeyAndDescriptionReactModel(SuitDefendantType.GetFor(input.DefendantType.Key));
            createResult.DefendantType.Key.ShouldBeEqualTo(expected.Key);
            createResult.DefendantType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_Capacity__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            // ReSharper disable once AssignNullToNotNullAttribute
            input.Capacity = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Capacity__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var expected = new KeyAndDescriptionReactModel(Capacity.GetFor(input.Capacity.Key));
            createResult.Capacity.Key.ShouldBeEqualTo(expected.Key);
            createResult.Capacity.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_ServiceType__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            // ReSharper disable once AssignNullToNotNullAttribute
            input.ServiceType = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceType__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var expected = new KeyAndDescriptionReactModel(ServiceType.GetFor(input.ServiceType.Key));
            createResult.ServiceType.Key.ShouldBeEqualTo(expected.Key);
            createResult.ServiceType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_ServicePartyType__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            // ReSharper disable once AssignNullToNotNullAttribute
            input.ServicePartyType = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_ServicePartyType__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(input.ServicePartyType.Key));
            createResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            createResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_Alias__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.Alias = Guid.NewGuid() + " Alias";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.Alias.ShouldBeEqualTo(input.Alias);
        }
        [Test]
        [Retry(2)]
        public void Given_Alias_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Alias = new string('x', CommonDefendantMap.AliasMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Information__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.Information = Guid.NewGuid() + " Information";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.Information.ShouldBeEqualTo(input.Information);
        }
        [Test]
        [Retry(2)]
        public void Given_Information_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Information = new string('x', CommonDefendantMap.InformationMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_LienReference__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.LienReference = Guid.NewGuid() + " LienReference";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.LienReference.ShouldBeEqualTo(input.LienReference);
        }
        [Test]
        [Retry(2)]
        public void Given_LienReference_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.LienReference = new string('x', CommonDefendantMap.LienReferenceMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_SpecialInstructions__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.SpecialInstructions = Guid.NewGuid() + " SpecialInstructions";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.SpecialInstructions.ShouldBeEqualTo(input.SpecialInstructions);
        }
        [Test]
        [Retry(2)]
        public void Given_SpecialInstructions_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.SpecialInstructions = new string('x', CommonDefendantMap.SpecialInstructionsMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceParty__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.ServiceParty = Guid.NewGuid() + " ServiceParty";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.ServiceParty.ShouldBeEqualTo(input.ServiceParty);
        }
        [Test]
        [Retry(2)]
        public void Given_ServiceParty_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.ServiceParty = new string('x', CommonDefendantMap.ServicePartyMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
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
            createResult.MailingAddress.ShouldBeEqualToAddress(input.MailingAddress);
            createResult.CanDownloadLabel.ShouldBeTrue();
            createResult.HasMailingAddress.ShouldBeTrue();
        }

        [Test][Retry(2)]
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
            createResult.ServiceAddress.ShouldBeEqualToAddress(input.ServiceAddress);
            createResult.CanDownloadLabel.ShouldBeTrue();
            createResult.HasMailingAddress.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_BusinessIncorporationState__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            input.BusinessIncorporationState = new KeyAndDescriptionReactModel(State.Texas);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.BusinessIncorporationState.Key.ShouldBeEqualTo(input.BusinessIncorporationState.Key);
            createResult.BusinessIncorporationState.Description.ShouldBeEqualTo(input.BusinessIncorporationState.Description);
        }

        [Test][Retry(2)]
        public void Given_BusinessStatus__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);
            var businessStatusTypes = SubcutaneousListsControllerWrapper.GetBusinessStatusTypes();
            var selectedBusinessStatusType = businessStatusTypes[new Random().Next(businessStatusTypes.Count)];
            input.BusinessStatus = selectedBusinessStatusType;

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.BusinessStatus.Key.ShouldBeEqualTo(input.BusinessStatus.Key);
            createResult.BusinessStatus.Description.ShouldBeEqualTo(input.BusinessStatus.Description);
        }
        
        [Test][Retry(2)]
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
            createResult.CommonServiceParty.Key.ShouldBeEqualTo(input.CommonServiceParty.Key);
            createResult.CommonServiceParty.Description.ShouldBeEqualTo(input.CommonServiceParty.Description);
        }
        
        [Test][Retry(2)]
        public void Given_Phone__success__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            input.Phone = new ReactPhoneModel("512 555 1212", "332");
            var expected = new ReactPhoneModel("5125551212", "332");

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.Phone.ShouldBeEqualToPhone(expected);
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
            createResult.SecretaryOfStateType.Key.ShouldBeEqualTo(input.SecretaryOfStateType.Key);
            createResult.SecretaryOfStateType.Description.ShouldBeEqualTo(input.SecretaryOfStateType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_CommonServiceParty__should_populate_the_field_on_the_response()
        {
            var input = new CommonDefendantReactModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Create(input);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(input.ServicePartyType.Key));
            createResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            createResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}