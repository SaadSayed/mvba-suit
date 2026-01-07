using System.Collections.Generic;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Attorneys
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new BankruptcyAttorneyReactModel();

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Name = "";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            
            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Name = new string('x', BankruptcyAttorneyMap.NameMaxLength + 1);

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_FirmName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.FirmName = new string('x', BankruptcyAttorneyMap.FirmNameMaxLength + 1);

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_Email_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Email = new string('x', BankruptcyAttorneyMap.EmailMaxLength)+"@mvbalaw.com";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Name = " ";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.ContactDetails.Address.ShouldBeEqualToAddress(createResult.ContactDetails.Address);
        }

        [Test][Retry(2)]
        public void Given_FirmName__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.FirmName = "MVBA";

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.ContactDetails.FirmName.ShouldNotBeNullOrEmpty();
            updateResult.ContactDetails.FirmName.ShouldBeEqualTo(createResult.ContactDetails.FirmName);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.ContactDetails.Fax)).Result;
            updateResult.ContactDetails.Fax.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.ContactDetails.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.ContactDetails.Phone)).Result;
            updateResult.ContactDetails.Phone.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.ContactDetails.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Email__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ContactDetails.Email = "Bob@mvbalaw.com";

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.ContactDetails.Email.ShouldBeEqualTo(createResult.ContactDetails.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            
            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            
            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.ContactDetails.Name.ShouldBeEqualTo(createResult.ContactDetails.Name);
        }

        [Test][Retry(2)]
        public void Given_no_ServiceTypeKey__should_populate_the_default_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            
            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.ElectronicNotification.Key);
            updateResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.ElectronicNotification.Description);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_ServiceTypeKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.ServiceType = new KeyAndDescriptionReactModel(BankruptcyServiceType.Fax.Key + "x", BankruptcyServiceType.Fax.Key + "x");

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_a_valid_ServiceTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            var serviceType = BankruptcyServiceType.Fax;
            createResult.ServiceType = new KeyAndDescriptionReactModel(serviceType);

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.ServiceType.Key.ShouldBeEqualTo(createResult.ServiceType.Key);
            updateResult.ServiceType.Description.ShouldBeEqualTo(createResult.ServiceType.Description);
        }

        [Test][Retry(2)]
        public void Given_Inactive__should_populate_the_default_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.Inactive = true;

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_Inactive__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.Inactive = true;

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            
            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            
            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success_and_the_Attorney_is_deactivated__should_set_Inactive_to_true()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.Inactive = true;

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success_and_the_Attorney_is_active__should_set_Inactive_to_false()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.Inactive = false;
            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.Inactive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_invalid_LinkedParticipant_ids__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            createResult.LinkedParticipants = new List<string>
            {
                "66"
            };

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedParticipants__should_populate_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyCase = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            var participant = new Participant
            {
                BankruptcyCase = bankruptcyCase,
                Name = "Bob",
                ParticipantType = BankruptcyParticipantType.Custom,
                CustomParticipantType = "foo"
            };
            var alert = mediator.SaveToSqlServer(participant);
            if (!alert.IsSuccess())
            {
                Assert.Fail(alert.Text);
            }
            bankruptcyCase.Participants.Add(participant);
            createResult.LinkedParticipants = new List<string>
            {
                participant.Id.ToString()
            };

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.LinkedParticipants.ShouldNotBeNull();
            updateResult.LinkedParticipants.Count.ShouldBeEqualTo(1);
            updateResult.LinkedParticipants[0].ShouldBeEqualTo(createResult.LinkedParticipants[0]);
        }

        [Test]
        [Retry(2)]
        public void Given_valid_LinkedParticipant_is_removed__should_populate_the_result_and_also_update_the_LinkedAttorney_on_the_Participant()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyCase = mediator.GetBankruptcyCase(model.BankruptcyCaseId);
            var participant = new Participant
            {
                BankruptcyCase = bankruptcyCase,
                Name = "Bob",
                ParticipantType = BankruptcyParticipantType.Custom,
                CustomParticipantType = "foo"
            };
            var alert = mediator.SaveToSqlServer(participant);
            if (!alert.IsSuccess())
            {
                Assert.Fail(alert.Text);
            }
            bankruptcyCase.Participants.Add(participant);
            createResult.LinkedParticipants = new List<string>
            {
                participant.Id.ToString()
            };

            var updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(createResult);
            updateResult.LinkedParticipants.ShouldNotBeNull();
            updateResult.LinkedParticipants.Count.ShouldBeEqualTo(1);
            var participantGetResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(participant.Id.ToString());
            participantGetResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);

            // ReSharper disable once AssignNullToNotNullAttribute
            updateResult.LinkedParticipants = null; // Json deserializes empty list to null
            updateResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(updateResult);
            updateResult.LinkedParticipants.ShouldNotBeNull();
            updateResult.LinkedParticipants.Count.ShouldBeEqualTo(0);

            participantGetResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(participant.Id.ToString());
            participantGetResult.LinkedAttorneys.Count.ShouldBeEqualTo(0);
        }

    }
}