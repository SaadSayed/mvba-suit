using System;
using System.Collections.Generic;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Trustees
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTrusteesReactController>(c => c.Create(null));
        }
        
        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            createResult.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.Address.ShouldBeEqualToAddress(createResult.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Ssn()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Debtor);
            createResult.ServiceType = new KeyAndDescriptionReactModel("", ""); // was set automatically
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.Ssn.ShouldBeEqualTo("");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_CorporateTaxId()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            createResult.ServiceType = new KeyAndDescriptionReactModel("",""); // was set automatically
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.CorporateTaxId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);

            createResult.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Fax)).Result;
            updateResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);

            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            updateResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }


        [Test][Retry(2)]
        public void Given_Email__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);

            createResult.Email = "Bob@mvbalaw.com";
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.Email.ShouldBeEqualTo(createResult.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            createResult.Name = Guid.NewGuid().ToString();
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.Name.ShouldBeEqualTo(createResult.Name);
        }

        [Test][Retry(2)]
        public void Given_no_ServiceTypeKey__should_populate_the_default_value_in_the_result()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);
            model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.ServiceType = new KeyAndDescriptionReactModel("",""); // b/c changing the model
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Key);
            updateResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Description);
        }


        [Test][Retry(2)]
        public void Given_a_valid_ServiceTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);

            createResult.ServiceType = new KeyAndDescriptionReactModel(BankruptcyServiceType.Fax);
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.ServiceType.Key.ShouldBeEqualTo(createResult.ServiceType.Key);
            updateResult.ServiceType.Description.ShouldBeEqualTo(createResult.ServiceType.Description);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_ParticipantType()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Trustee.Key);
            updateResult.ParticipantType.Description.ShouldBeEqualTo(BankruptcyParticipantType.Trustee.Description);
        }

        [Test][Retry(2)]
        public void Given_stored_PropertyType_is_different__should_update_the_ParticipantType()
        {
            var model = new CreateBankruptcyClaimsAgentReact.Request();
            ClaimsAgents.Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimsAgentsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Trustee.Key);
            updateResult.ParticipantType.Description.ShouldBeEqualTo(BankruptcyParticipantType.Trustee.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(createResult.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedAttorney_ids__should_populate_the_result()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(participantCreateRequest);

            createResult.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.LinkedAttorneys.ShouldNotBeNull();
            updateResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            updateResult.LinkedAttorneys[0].ShouldBeEqualTo(createResult.LinkedAttorneys[0]);
        }

        [Test][Retry(2)]
        public void Given_LinkedAttorney_id_is_removed__should_populate_the_result()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var createParticipantRequest = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(createParticipantRequest, attorneyCreateRequest.BankruptcyCaseId);

            createParticipantRequest.LinkedAttorneys = new List<string>{createAttorneyResult.Id};
            
            // make sure they are linked from both sides after create
            var createParticipantResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(createParticipantRequest);
            createParticipantResult.LinkedAttorneys.ShouldNotBeNull();
            createParticipantResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            createParticipantResult.LinkedAttorneys[0].ShouldBeEqualTo(createParticipantRequest.LinkedAttorneys[0]);
            var getAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createAttorneyResult.Id);
            getAttorneyResult.LinkedParticipants.ShouldNotBeNull();
            getAttorneyResult.LinkedParticipants.Count.ShouldBeEqualTo(1);
            getAttorneyResult.LinkedParticipants[0].ShouldBeEqualTo(createParticipantResult.Id);

            // make sure they are no longer linked from both sides after update
            createParticipantResult.LinkedAttorneys = new List<string>();
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createParticipantResult);
            updateResult.LinkedAttorneys.ShouldNotBeNull();
            updateResult.LinkedAttorneys.Count.ShouldBeEqualTo(0);

            getAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createAttorneyResult.Id);
            getAttorneyResult.LinkedParticipants.ShouldNotBeNull();
            getAttorneyResult.LinkedParticipants.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FKAs()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);

            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.FKAs.Count.ShouldBeEqualTo(0);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_AKAs()
        {
            var model = new CreateBankruptcyTrusteeReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Create(model);

            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyTrusteesReactControllerWrapper.Update(createResult);
            updateResult.AKAs.Count.ShouldBeEqualTo(0);
        }
    }
}