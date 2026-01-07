using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Participants
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyParticipantsReactController>(c => c.Create(null));
        }
        
        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Address.ShouldBeEqualToAddress(createResult.Address);
        }

        [Test][Retry(2)]
        public void Given_SSN_and_ParticipantType_is_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Debtor);
            createResult.ServiceType = new KeyAndDescriptionReactModel("", ""); // was set automatically
            createResult.Ssn = "444551231";
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Ssn.ShouldNotBeNullOrEmpty();
            updateResult.Ssn.ShouldBeEqualTo("xxx-xx-1231");
        }
        
        [Test][Retry(2)]
        public void Given_CorporateTaxId_and_ParticipantType_is_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Debtor);
            createResult.ServiceType = new KeyAndDescriptionReactModel("",""); // was set automatically
            createResult.CorporateTaxId = "MVBA";
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.CorporateTaxId.ShouldNotBeNullOrEmpty();
            updateResult.CorporateTaxId.ShouldBeEqualTo(createResult.CorporateTaxId);
        }

        [Test][Retry(2)]
        public void Given_Fax_and_ParticipantType_is_NOT_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Trustee);

            createResult.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Fax)).Result;
            updateResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test]
        [Retry(2)]
        public void Given_Phone_and_ParticipantType_is_Debtor_and_NOT_ProSe__should_NOT_return_error_alert_and_NOT_save_the_phone()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.IsProSe = false;
            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Phone.Number.ShouldBeEqualTo("");
        }

        [Test]
        [Retry(2)]
        public void Given_Phone_and_ParticipantType_is_Debtor_and_is_ProSe__should_save_the_phone()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.IsProSe = true;
            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            var expected = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            updateResult.Phone.Number.ShouldBeEqualTo(expected.Number);
            updateResult.Phone.Extension.ShouldBeEqualTo(expected.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone_and_ParticipantType_is_NOT_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel("Buyer", "Buyer"); // custom

            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            updateResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test]
        [Retry(2)]
        public void Given_Email_and_ParticipantType_is_Debtor_and_NOT_ProSe__should_NOT_return_error_alert_and_NOT_save_the_value()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.Email = "Bob@mvbalaw.com";
            createResult.IsProSe = false;

            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Email.ShouldBeEqualTo("");
        }

        [Test]
        [Retry(2)]
        public void Given_Email_and_ParticipantType_is_Debtor_and_is_ProSe__should_save_the_email()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.Email = "Bob@mvbalaw.com";
            createResult.IsProSe = true;

            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Email.ShouldBeEqualTo(createResult.Email);
        }


        [Test][Retry(2)]
        public void Given_Email_and_ParticipantType_is_NOT_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.USTrustee);

            createResult.Email = "Bob@mvbalaw.com";
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Email.ShouldBeEqualTo(createResult.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.Name = Guid.NewGuid().ToString();
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.Name.ShouldBeEqualTo(createResult.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_a_valid_ServiceType_and_ParticipantType_is_Debtor_and_is_ProSe__should_save_the_ServiceType()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.ServiceType = new KeyAndDescriptionReactModel(BankruptcyServiceType.Mail);
            createResult.IsProSe = true;
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);

            updateResult.ServiceType.Key.ShouldBeEqualTo(createResult.ServiceType.Key);
        }

        [Test]
        [Retry(2)]
        public void Given_a_valid_ServiceType_and_ParticipantType_is_Debtor_and_is_NOT_ProSe__should_NOT_return_error_alert_and_NOT_save_the_ServiceType()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;
            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.ServiceType = new KeyAndDescriptionReactModel(BankruptcyServiceType.Fax);
            createResult.IsProSe = false;
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);

            updateResult.ServiceType.Key.ShouldBeEqualTo(""); // user might have changed participant type and UI not clear the field
        }

        [Test][Retry(2)]
        public void Given_no_ServiceType_and_ParticipantType_is_not_Debtor__should_populate_the_default_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Trustee.Key;
            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.ServiceType = new KeyAndDescriptionReactModel("",""); // b/c changing the model
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Key);
            updateResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Description);
        }


        [Test][Retry(2)]
        public void Given_a_valid_ServiceTypeKey_and_ParticipantType_is_not_Debtor__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Trustee);

            createResult.ServiceType = new KeyAndDescriptionReactModel(BankruptcyServiceType.Fax);
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.ServiceType.Key.ShouldBeEqualTo(createResult.ServiceType.Key);
            updateResult.ServiceType.Description.ShouldBeEqualTo(createResult.ServiceType.Description);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_ParticipantType__should_treat_it_as_custom()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Trustee.Key + "x", BankruptcyParticipantType.Trustee.Key + "x");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Custom.Key);
            updateResult.ParticipantType.Description.ShouldBeEqualTo(createResult.ParticipantType.Description);
        }

        [Test][Retry(2)]
        public void Given_a_valid_ParticipantType__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.USTrustee);
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.ParticipantType.Key.ShouldBeEqualTo(createResult.ParticipantType.Key);
            updateResult.ParticipantType.Description.ShouldBeEqualTo(createResult.ParticipantType.Description);
        }
        
        [Test][Retry(2)]
        public void Given_ParticipantType_is_custom__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel("Foo", "Foo");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Custom.Key);
            updateResult.ParticipantType.Description.ShouldBeEqualTo(createResult.ParticipantType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(createResult.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_IsProSe_is_true__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.IsProSe = true;
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.IsProSe.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_IsProSe_is_true__should_create_ProSe_Attorney()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            createResult.IsProSe = true;
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.LinkedAttorneys.Count.ShouldBeEqualTo(0);

            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcyCase.Attorneys.Count.ShouldBeEqualTo(1);
            bankruptcyCase.Attorneys.First().IsProSe.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedAttorney_ids_and_NOT_ProSe__should_populate_the_result()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(participantCreateRequest);
            createResult.IsProSe = false;
            createResult.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.LinkedAttorneys.ShouldNotBeNull();
            updateResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            updateResult.LinkedAttorneys[0].ShouldBeEqualTo(createResult.LinkedAttorneys[0]);
        }

        [Test]
        [Retry(2)]
        public void Given_valid_LinkedAttorney_ids_and_is_ProSe__should_not_save_the_attorneys()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(participantCreateRequest);
            createResult.IsProSe = true;
            createResult.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.LinkedAttorneys.ShouldNotBeNull();
            updateResult.LinkedAttorneys.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_one_FKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.FKAs = new List<string>
            {
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.FKAs.Count.ShouldBeEqualTo(createResult.FKAs.Count);
            updateResult.FKAs.ShouldContainAll(createResult.FKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.FKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.FKAs.Count.ShouldBeEqualTo(createResult.FKAs.Count);
            updateResult.FKAs.ShouldContainAll(createResult.FKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.FKAs = new List<string>
            {
                "abc",
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.FKAs.Count.ShouldBeEqualTo(1);
            updateResult.FKAs.ShouldContainAll(createResult.FKAs.Distinct());
        }


        [Test][Retry(2)]
        public void Given_one_AKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.AKAs = new List<string>
            {
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.AKAs.Count.ShouldBeEqualTo(createResult.AKAs.Count);
            updateResult.AKAs.ShouldContainAll(createResult.AKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.AKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.AKAs.Count.ShouldBeEqualTo(createResult.AKAs.Count);
            updateResult.AKAs.ShouldContainAll(createResult.AKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);

            createResult.AKAs = new List<string>
            {
                "abc",
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Update(createResult);
            updateResult.AKAs.Count.ShouldBeEqualTo(1);
            updateResult.AKAs.ShouldContainAll(createResult.AKAs.Distinct());
        }
    }
}