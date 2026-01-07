using System.Collections.Generic;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using CreateBankruptcyAttorneyReact = SuitSystem.Core.Web.Actions.Bankruptcy.CreateBankruptcyAttorneyReact;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.CustomParticipants
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCustomParticipantsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Name = new string('x', ParticipantMap.NameMaxLength + 1);

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_Email_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Email = new string('x', ParticipantMap.EmailMaxLength)+"@mvbalaw.com";

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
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

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Ssn()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.Ssn.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CorporateTaxId()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.CorporateTaxId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            createResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Email__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Email = "Bob@mvbalaw.com";

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_no_ServiceTypeKey__should_populate_the_default_value_in_the_result()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.Mail.Key);
            createResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.Mail.Description);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_ServiceTypeKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key + "x";

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_a_valid_ServiceTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(model.ServiceTypeKey);
            createResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.Fax.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ParticipantType()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Custom.Key);
            createResult.ParticipantType.Description.ShouldBeEqualTo(model.CustomParticipantType);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_invalid_LinkedAttorney_ids__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.LinkedAttorneys = new List<string>
            {
                "66"
            };

            SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedAttorney_ids__should_populate_the_result()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            participantCreateRequest.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(participantCreateRequest);
            createResult.LinkedAttorneys.ShouldNotBeNull();
            createResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            createResult.LinkedAttorneys[0].ShouldBeEqualTo(participantCreateRequest.LinkedAttorneys[0]);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FKAs()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AKAs()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            createResult.AKAs.Count.ShouldBeEqualTo(0);
        }

    }
}
