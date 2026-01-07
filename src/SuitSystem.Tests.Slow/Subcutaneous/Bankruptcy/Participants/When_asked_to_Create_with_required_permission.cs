using System.Collections.Generic;
using System.Linq;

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

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Participants
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyParticipantsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_ParticipantType__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.ParticipantType = "";

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Name = new string('x', ParticipantMap.NameMaxLength + 1);

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SSN_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Ssn = new string('x', ParticipantMap.SSNMaxLength + 1);

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_CorporateTaxId_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.CorporateTaxId = new string('x', ParticipantMap.CorporateTaxIdMaxLength + 1);

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Email_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Email = new string('x', ParticipantMap.EmailMaxLength)+"@mvbalaw.com";

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_ParticipantType_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.ParticipantType = new string('x', ParticipantMap.ParticipantTypeMaxLength + 1);

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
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

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_SSN_and_ParticipantType_is_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.Ssn = "444551231";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Ssn.ShouldNotBeNullOrEmpty();
            createResult.Ssn.ShouldBeEqualTo("xxx-xx-1231");
        }

        [Test][Retry(2)]
        public void Given_SSN_and_ParticipantType_is_NOT_Debtor__should_NOT_return_error_alert_and_NOT_save_the_value()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.USTrustee.Key;

            model.Ssn = "MVBA";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Ssn.ShouldBeEqualTo(""); // user might have changed participant type and UI not clear the field
        }

        [Test][Retry(2)]
        public void Given_CorporateTaxId_and_ParticipantType_is_NOT_Debtor__should_NOT_return_error_alert_and_NOT_save_the_value()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Trustee.Key;

            model.CorporateTaxId = "MVBA";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.CorporateTaxId.ShouldBeEqualTo(""); // user might have changed participant type or ProSe and UI not clear the field
        }

        [Test][Retry(2)]
        public void Given_CorporateTaxId_and_ParticipantType_is_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.CorporateTaxId = "MVBA";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.CorporateTaxId.ShouldNotBeNullOrEmpty();
            createResult.CorporateTaxId.ShouldBeEqualTo(model.CorporateTaxId);
        }

        [Test][Retry(2)]
        public void Given_Fax_and_ParticipantType_is_Debtor__should_return_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Fax_and_ParticipantType_is_NOT_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Trustee.Key;

            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            createResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone_and_ParticipantType_is_Debtor_and_NOT_ProSe__should_NOT_return_error_alert_and_NOT_save_the_phone()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.IsProSe = false;
            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Phone.Number.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_Phone_and_ParticipantType_is_Debtor_and_is_ProSe__should_save_the_phone()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.IsProSe = true;
            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var expected = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.Phone.Number.ShouldBeEqualTo(expected.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(expected.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone_and_ParticipantType_is_NOT_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = "Buyer"; // custom

            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Email_and_ParticipantType_is_Debtor_and_NOT_ProSe__should_NOT_return_error_alert_and_NOT_save_the_value()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.Email = "Bob@mvbalaw.com";
            model.IsProSe = false;

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo("");  // user might have changed participant type or ProSe and UI not clear the field
        }

        [Test]
        [Retry(2)]
        public void Given_Email_and_ParticipantType_is_Debtor_and_is_ProSe__should_save_the_email()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.Email = "Bob@mvbalaw.com";
            model.IsProSe = true;

            var createResult =SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_Email_and_ParticipantType_is_NOT_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.USTrustee.Key;

            model.Email = "Bob@mvbalaw.com";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_no_ServiceType__should_populate_the_default_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.Mail.Key);
            createResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.Mail.Description);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_ServiceType__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key + "x";

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_a_valid_ServiceType_and_ParticipantType_is_Debtor_and_is_ProSe__should_save_the_ServiceType()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;
            model.IsProSe = true;

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(model.ServiceTypeKey);
        }

        [Test][Retry(2)]
        public void Given_a_valid_ServiceType_and_ParticipantType_is_Debtor_and_is_NOT_ProSe__should_NOT_return_error_alert_and_NOT_save_the_ServiceType()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;
            model.IsProSe = false;

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(""); // user might have changed participant type or ProSe and UI not clear the field
        }

        [Test][Retry(2)]
        public void Given_a_valid_ServiceType__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Trustee.Key;

            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo(model.ServiceTypeKey);
            createResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.Fax.Description);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_ParticipantType__should_treat_it_as_custom()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Trustee.Key + "x";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType.Description.ShouldBeEqualTo(model.ParticipantType);
        }

        [Test][Retry(2)]
        public void Given_a_valid_ParticipantType__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.USTrustee.Key;

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType.Key.ShouldBeEqualTo(model.ParticipantType);
        }
        
        [Test][Retry(2)]
        public void Given_ParticipantType_is_custom__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = "Foo";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType.Description.ShouldBeEqualTo(model.ParticipantType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.IsProSe.ShouldBeFalse();

            Common.SetRequiredFields(model);
            model.IsProSe = true;
            createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.IsProSe.ShouldBeTrue();

        }

        [Test][Retry(2)]
        public void Given_invalid_LinkedAttorney_ids__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.LinkedAttorneys = new List<string>
            {
                "66"
            };

            SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedAttorney_ids_and_is_NOT_ProSe__should_populate_the_result()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            participantCreateRequest.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(participantCreateRequest);
            createResult.LinkedAttorneys.ShouldNotBeNull();
            createResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            createResult.LinkedAttorneys[0].ShouldBeEqualTo(participantCreateRequest.LinkedAttorneys[0]);
        }

        [Test]
        [Retry(2)]
        public void Given_valid_LinkedAttorney_ids_and_is_ProSe__should_remove_the_attorneys()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            participantCreateRequest.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };
            participantCreateRequest.IsProSe = true;

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(participantCreateRequest);
            createResult.LinkedAttorneys.ShouldNotBeNull();
            createResult.LinkedAttorneys.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_FKAs_and_ParticipantType_is_not_Debtor__should_NOT_return_an_error_alert_and_NOT_save_the_value()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Trustee.Key; // required

            model.FKAs = new List<string>
            {
                "abc"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(0); // user might have changed participant type and UI not clear the field
        }

        [Test][Retry(2)]
        public void Given_one_FKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            model.FKAs = new List<string>
            {
                "abc"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
            createResult.FKAs.ShouldContainAll(model.FKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            model.FKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
            createResult.FKAs.ShouldContainAll(model.FKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            model.FKAs = new List<string>
            {
                "abc",
                "abc"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(1);
            createResult.FKAs.ShouldContainAll(model.FKAs.Distinct());
        }

        [Test][Retry(2)]
        public void Given_AKAs_and_ParticipantType_is_not_Debtor__should_NOT_return_an_error_alert_and_NOT_save_the_AKAs()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.USTrustee.Key; // required

            model.AKAs = new List<string>
            {
                "abc"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model, expectSuccess: true);
            createResult.AKAs.Count.ShouldBeEqualTo(0); // user could have changed participant type and UI didn't clear the list
        }

        [Test][Retry(2)]
        public void Given_one_AKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            model.AKAs = new List<string>
            {
                "abc"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
            createResult.AKAs.ShouldContainAll(model.AKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            model.AKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
            createResult.AKAs.ShouldContainAll(model.AKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            model.AKAs = new List<string>
            {
                "abc",
                "abc"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.AKAs.Count.ShouldBeEqualTo(1);
            createResult.AKAs.ShouldContainAll(model.AKAs.Distinct());
        }
    }
}
