using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

using CreateBankruptcyAttorneyReact = SuitSystem.Core.Web.Actions.Bankruptcy.CreateBankruptcyAttorneyReact;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Debtors
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyDebtorsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.Name = new string('x', ParticipantMap.NameMaxLength + 1);

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SSN_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.Ssn = new string('x', ParticipantMap.SSNMaxLength + 1);

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_CorporateTaxId_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.CorporateTaxId = new string('x', ParticipantMap.CorporateTaxIdMaxLength + 1);

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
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

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_SSN__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.Ssn = "444551231";

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Ssn.ShouldNotBeNullOrEmpty();
            createResult.Ssn.ShouldBeEqualTo("xxx-xx-1231");
        }

        [Test][Retry(2)]
        public void Given_CorporateTaxId__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.CorporateTaxId = "MVBA";

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.CorporateTaxId.ShouldNotBeNullOrEmpty();
            createResult.CorporateTaxId.ShouldBeEqualTo(model.CorporateTaxId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ParticipantType()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Key);
            createResult.ParticipantType.Description.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Description);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_invalid_LinkedAttorney_ids__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);
            model.LinkedAttorneys = new List<string>
            {
                "66"
            };

            SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_valid_LinkedAttorney_ids__should_populate_the_result()
        {
            var attorneyCreateRequest = new CreateBankruptcyAttorneyReact.Request();
            Attorneys.Common.SetRequiredFields(attorneyCreateRequest);
            var createAttorneyResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(attorneyCreateRequest);

            var participantCreateRequest = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(participantCreateRequest, attorneyCreateRequest.BankruptcyCaseId);

            participantCreateRequest.LinkedAttorneys = new List<string>
            {
                createAttorneyResult.Id
            };

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(participantCreateRequest);
            createResult.LinkedAttorneys.ShouldNotBeNull();
            createResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            createResult.LinkedAttorneys[0].ShouldBeEqualTo(participantCreateRequest.LinkedAttorneys[0]);
        }

        [Test][Retry(2)]
        public void Given_one_FKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.FKAs = new List<string>
            {
                "abc"
            };

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
            createResult.FKAs.ShouldContainAll(model.FKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.FKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
            createResult.FKAs.ShouldContainAll(model.FKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_FKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.FKAs = new List<string>
            {
                "abc",
                "abc"
            };

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.FKAs.Count.ShouldBeEqualTo(1);
            createResult.FKAs.ShouldContainAll(model.FKAs.Distinct());
        }

        [Test][Retry(2)]
        public void Given_one_AKA__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.AKAs = new List<string>
            {
                "abc"
            };

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
            createResult.AKAs.ShouldContainAll(model.AKAs);
        }

        [Test][Retry(2)]
        public void Given_multiple_unique_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.AKAs = new List<string>
            {
                "abc",
                "bcd",
                "cde"
            };

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
            createResult.AKAs.ShouldContainAll(model.AKAs);
        }

        [Test][Retry(2)]
        public void Given_duplicate_AKAs__should_populate_the_result()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.AKAs = new List<string>
            {
                "abc",
                "abc"
            };

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.AKAs.Count.ShouldBeEqualTo(1);
            createResult.AKAs.ShouldContainAll(model.AKAs.Distinct());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Phone.Number.ShouldBeEqualTo("");
            createResult.Phone.Extension.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.Fax.Number.ShouldBeEqualTo("");
            createResult.Fax.Extension.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceType()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            createResult.ServiceType.Key.ShouldBeEqualTo("");
            createResult.ServiceType.Description.ShouldBeEqualTo("");
        }
    }
}
