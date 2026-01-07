using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Debtors
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyDebtorsReactController>(c => c.Create(null));
        }
        
        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.Address.ShouldBeEqualToAddress(createResult.Address);
        }

        [Test][Retry(2)]
        public void Given_SSN__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Debtor);
            createResult.ServiceType = new KeyAndDescriptionReactModel("", ""); // was set automatically
            createResult.Ssn = "444551231";
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.Ssn.ShouldNotBeNullOrEmpty();
            updateResult.Ssn.ShouldBeEqualTo("xxx-xx-1231");
        }
        
        [Test][Retry(2)]
        public void Given_CorporateTaxId__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.ParticipantType = new KeyAndDescriptionReactModel(BankruptcyParticipantType.Debtor);
            createResult.ServiceType = new KeyAndDescriptionReactModel("",""); // was set automatically
            createResult.CorporateTaxId = "MVBA";
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.CorporateTaxId.ShouldNotBeNullOrEmpty();
            updateResult.CorporateTaxId.ShouldBeEqualTo(createResult.CorporateTaxId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Name = Guid.NewGuid().ToString();
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.Name.ShouldBeEqualTo(createResult.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ParticipantType()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.ParticipantType.Key.ShouldBeEqualTo(createResult.ParticipantType.Key);
            updateResult.ParticipantType.Description.ShouldBeEqualTo(createResult.ParticipantType.Description);
        }

        [Test][Retry(2)]
        public void Given_stored_PropertyType_is_different__should_update_the_ParticipantType()
        {
            var model = new CreateBankruptcyClaimsAgentReact.Request();
            ClaimsAgents.Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyClaimsAgentsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Key);
            updateResult.ParticipantType.Description.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(createResult.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_IsProSe_is_true__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.IsProSe = true;
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.IsProSe.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_IsProSe_is_true__should_create_ProSe_Attorney()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.IsProSe = true;
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.LinkedAttorneys.Count.ShouldBeEqualTo(0);

            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(model.BankruptcyCaseId);
            bankruptcyCase.Attorneys.Count.ShouldBeEqualTo(1);
            bankruptcyCase.Attorneys.First().IsProSe.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedAttorney_ids__should_populate_the_result()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(participantCreateRequest);

            createResult.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.LinkedAttorneys.ShouldNotBeNull();
            updateResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            updateResult.LinkedAttorneys[0].ShouldBeEqualTo(createResult.LinkedAttorneys[0]);
        }

        [Test][Retry(2)]
        public void Given_one_FKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);

            createResult.FKAs = new List<string>
            {
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.FKAs.Count.ShouldBeEqualTo(createResult.FKAs.Count);
            updateResult.FKAs.ShouldContainAll(createResult.FKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);

            createResult.FKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.FKAs.Count.ShouldBeEqualTo(createResult.FKAs.Count);
            updateResult.FKAs.ShouldContainAll(createResult.FKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);

            createResult.FKAs = new List<string>
            {
                "abc",
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.FKAs.Count.ShouldBeEqualTo(1);
            updateResult.FKAs.ShouldContainAll(createResult.FKAs.Distinct());
        }


        [Test][Retry(2)]
        public void Given_one_AKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);

            createResult.AKAs = new List<string>
            {
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.AKAs.Count.ShouldBeEqualTo(createResult.AKAs.Count);
            updateResult.AKAs.ShouldContainAll(createResult.AKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);

            createResult.AKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.AKAs.Count.ShouldBeEqualTo(createResult.AKAs.Count);
            updateResult.AKAs.ShouldContainAll(createResult.AKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);

            createResult.AKAs = new List<string>
            {
                "abc",
                "abc"
            };
            createResult.ServiceType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.AKAs.Count.ShouldBeEqualTo(1);
            updateResult.AKAs.ShouldContainAll(createResult.AKAs.Distinct());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceType()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.ServiceType.Key.ShouldBeEqualTo("");
            updateResult.ServiceType.Description.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.Phone.Number.ShouldBeEqualTo("");
            updateResult.Phone.Extension.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.Fax.Number.ShouldBeEqualTo("");
            updateResult.Fax.Extension.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Update(createResult);
            updateResult.Email.ShouldBeEqualTo("");
        }
    }
}