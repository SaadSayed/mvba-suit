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
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonDefendantReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonDefendantsReactController>(c => c.Create(null));
            var model = new CommonDefendantReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCommonDefendantsReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = new CommonDefendantReactModel();
            Common.SetRequiredFields(model);
            model.Id = "x";
            SubcutaneousCommonDefendantsReactControllerWrapper.Update(model, expectSuccess:false, expectedStatusCode: 404);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            _saved.Name = "";
            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }
        
        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            Common.SetRequiredFields(_saved);
            _saved.Name = Common.GetRandomName();
            var updated = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(_saved.Name);
        }
        
        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_and_Name_only_contains_spaces__should_return_an_error_alert()
        {
            _saved.Name = " ";

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Name = new string('x', CommonDefendantMap.NameMaxLength + 1);
            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_Name__should_populate_the_field_on_the_response()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.Name.ShouldBeEqualTo(_saved.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_Description__should_return_an_error_alert()
        {
            _saved.Description = "";

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_and_Description_only_contains_spaces__should_return_an_error_alert()
        {
            _saved.Description = " ";

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Description_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Description = new string('x', CommonDefendantMap.DescriptionMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Description__should_populate_the_field_on_the_response()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.Description.ShouldBeEqualTo(_saved.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_DefendantType__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.DefendantType = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_DefendantType__should_populate_the_field_on_the_response()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            var expected = new KeyAndDescriptionReactModel(SuitDefendantType.GetFor(_saved.DefendantType.Key));
            createResult.DefendantType.Key.ShouldBeEqualTo(expected.Key);
            createResult.DefendantType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_Capacity__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.Capacity = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Capacity__should_populate_the_field_on_the_response()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            var expected = new KeyAndDescriptionReactModel(Capacity.GetFor(_saved.Capacity.Key));
            createResult.Capacity.Key.ShouldBeEqualTo(expected.Key);
            createResult.Capacity.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_ServiceType__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.ServiceType = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceType__should_populate_the_field_on_the_response()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            var expected = new KeyAndDescriptionReactModel(ServiceType.GetFor(_saved.ServiceType.Key));
            createResult.ServiceType.Key.ShouldBeEqualTo(expected.Key);
            createResult.ServiceType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_ServicePartyType__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.ServicePartyType = null;

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_ServicePartyType__should_populate_the_field_on_the_response()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(_saved.ServicePartyType.Key));
            createResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            createResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_Alias__should_populate_the_field_on_the_response()
        {
            _saved.Alias = Guid.NewGuid() + " Alias";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.Alias.ShouldBeEqualTo(_saved.Alias);
        }
        [Test]
        [Retry(2)]
        public void Given_Alias_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Alias = new string('x', CommonDefendantMap.AliasMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_Information__should_populate_the_field_on_the_response()
        {
            _saved.Information = Guid.NewGuid() + " Information";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.Information.ShouldBeEqualTo(_saved.Information);
        }
        [Test]
        [Retry(2)]
        public void Given_Information_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Information = new string('x', CommonDefendantMap.InformationMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_LienReference__should_populate_the_field_on_the_response()
        {
            _saved.LienReference = Guid.NewGuid() + " LienReference";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.LienReference.ShouldBeEqualTo(_saved.LienReference);
        }
        [Test]
        [Retry(2)]
        public void Given_LienReference_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.LienReference = new string('x', CommonDefendantMap.LienReferenceMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_SpecialInstructions__should_populate_the_field_on_the_response()
        {
            _saved.SpecialInstructions = Guid.NewGuid() + " SpecialInstructions";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.SpecialInstructions.ShouldBeEqualTo(_saved.SpecialInstructions);
        }
        [Test]
        [Retry(2)]
        public void Given_SpecialInstructions_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.SpecialInstructions = new string('x', CommonDefendantMap.SpecialInstructionsMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceParty__should_populate_the_field_on_the_response()
        {
            _saved.ServiceParty = Guid.NewGuid() + " ServiceParty";

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.ServiceParty.ShouldBeEqualTo(_saved.ServiceParty);
        }
        [Test]
        [Retry(2)]
        public void Given_ServiceParty_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.ServiceParty = new string('x', CommonDefendantMap.ServicePartyMaxLength + 1);

            SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_MailingAddress__should_populate_the_field_on_the_response()
        {
            _saved.MailingAddress = new ReactGlobalAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "0700",
                Country = new KeyAndDescriptionReactModel(Country.UnitedStates)
            };

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.MailingAddress.ShouldBeEqualToAddress(_saved.MailingAddress);
            createResult.CanDownloadLabel.ShouldBeTrue();
            createResult.HasMailingAddress.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_ServiceAddress__should_populate_the_field_on_the_response()
        {
            _saved.ServiceAddress = new ReactGlobalAddressModelWithCounty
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

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.ServiceAddress.ShouldBeEqualToAddress(_saved.ServiceAddress);
            createResult.CanDownloadLabel.ShouldBeTrue();
            createResult.HasMailingAddress.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_BusinessIncorporationState__should_populate_the_field_on_the_response()
        {
            _saved.BusinessIncorporationState = new KeyAndDescriptionReactModel(State.Texas);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.BusinessIncorporationState.Key.ShouldBeEqualTo(_saved.BusinessIncorporationState.Key);
            createResult.BusinessIncorporationState.Description.ShouldBeEqualTo(_saved.BusinessIncorporationState.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_BusinessStatus__should_populate_the_field_on_the_response()
        {
            var businessStatusTypes = SubcutaneousListsControllerWrapper.GetBusinessStatusTypes();
            var selectedBusinessStatusType = businessStatusTypes[new Random().Next(businessStatusTypes.Count)];
            _saved.BusinessStatus = selectedBusinessStatusType;

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.BusinessStatus.Key.ShouldBeEqualTo(_saved.BusinessStatus.Key);
            createResult.BusinessStatus.Description.ShouldBeEqualTo(_saved.BusinessStatus.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_CommonServiceParty__success__should_populate_the_field_on_the_response()
        {
            var commonServicePartyReactModel = new CommonServicePartyReactModel();
            CommonServiceParties_React.Common.SetRequiredFields(commonServicePartyReactModel);
            var commonServicePartyCreateResult = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(commonServicePartyReactModel);
            var commonServiceParty = IoCUtility.GetInstance<IMediator>().GetCommonServiceParty(commonServicePartyCreateResult.Id);
            _saved.CommonServiceParty = new KeyAndDescriptionReactModel(commonServiceParty);

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.CommonServiceParty.Key.ShouldBeEqualTo(_saved.CommonServiceParty.Key);
            createResult.CommonServiceParty.Description.ShouldBeEqualTo(_saved.CommonServiceParty.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_Phone__success__should_populate_the_field_on_the_response()
        {
            _saved.Phone = new ReactPhoneModel("512 555 1212", "332");
            var expected = new ReactPhoneModel("5125551212", "332");

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.Phone.ShouldBeEqualToPhone(expected);
        }
        [Test]
        [Retry(2)]
        public void Given_SecretaryOfStateType__should_populate_the_field_on_the_response()
        {
            var secretaryOfStateTypes = SubcutaneousListsControllerWrapper.GetSecretaryOfStateTypes();
            var secretaryOfStateType = secretaryOfStateTypes[new Random().Next(secretaryOfStateTypes.Count)];
            _saved.SecretaryOfStateType = new KeyAndDescriptionReactModel(SecretaryOfStateType.GetFor(secretaryOfStateType.Key));

            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.SecretaryOfStateType.Key.ShouldBeEqualTo(_saved.SecretaryOfStateType.Key);
            createResult.SecretaryOfStateType.Description.ShouldBeEqualTo(_saved.SecretaryOfStateType.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_CommonServiceParty__should_populate_the_field_on_the_response()
        {
            var createResult = SubcutaneousCommonDefendantsReactControllerWrapper.Update(_saved);
            var expected = new KeyAndDescriptionReactModel(ServicePartyType.GetFor(_saved.ServicePartyType.Key));
            createResult.ServicePartyType.Key.ShouldBeEqualTo(expected.Key);
            createResult.ServicePartyType.Description.ShouldBeEqualTo(expected.Description);
        }
    }
}