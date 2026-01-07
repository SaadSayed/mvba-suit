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
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Attorneys
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.Name = new string('x', BankruptcyAttorneyMap.NameMaxLength + 1);

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_FirmName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.FirmName = new string('x', BankruptcyAttorneyMap.FirmNameMaxLength + 1);

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_Email_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.Email = new string('x', BankruptcyAttorneyMap.EmailMaxLength)+"@mvbalaw.com";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.Address = new RequestUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                StateKey = State.Texas.Key,
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.ContactDetails.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_FirmName__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.FirmName = "MVBA";

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.ContactDetails.FirmName.ShouldNotBeNullOrEmpty();
            createResult.ContactDetails.FirmName.ShouldBeEqualTo(model.FirmName);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            createResult.ContactDetails.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.ContactDetails.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.ContactDetails.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.ContactDetails.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Email__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.Email = "Bob@mvbalaw.com";

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.ContactDetails.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.ContactDetails.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_no_ServiceTypeKey__should_populate_the_default_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.ElectronicNotification.Key);
            createResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.ElectronicNotification.Description);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_ServiceTypeKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key + "x";

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_a_valid_ServiceTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var serviceType = BankruptcyServiceType.Fax;
            model.ServiceTypeKey = serviceType.Key;

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(model.ServiceTypeKey);
            createResult.ServiceType.Description.ShouldBeEqualTo(serviceType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_invalid_LinkedParticipant_ids__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.LinkedParticipants = new List<string>
            {
                "66"
            };

            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode:422);
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedParticipants__should_populate_the_result()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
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
            model.LinkedParticipants = new List<string>
            {
                participant.Id.ToString()
            };

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.LinkedParticipants.ShouldNotBeNull();
            createResult.LinkedParticipants.Count.ShouldBeEqualTo(1);
            createResult.LinkedParticipants[0].ShouldBeEqualTo(model.LinkedParticipants[0]);
        }

        [Test][Retry(2)]
        public void Given_success___should_set_Inactive_to_false()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            createResult.Inactive.ShouldBeFalse();
        }
    }
}
