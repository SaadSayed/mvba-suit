using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Debtors
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyDebtorsReactController>(c => c.Create(null));
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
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
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SSN()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.Ssn = "444551231";

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.Ssn.ShouldNotBeNullOrEmpty();
            getResult.Ssn.ShouldBeEqualTo("xxx-xx-1231");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_CorporateTaxId()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            model.CorporateTaxId = "MVBA";

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.CorporateTaxId.ShouldNotBeNullOrEmpty();
            getResult.CorporateTaxId.ShouldBeEqualTo(model.CorporateTaxId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ParticipantType()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Key);
            getResult.ParticipantType.Description.ShouldBeEqualTo(BankruptcyParticipantType.Debtor.Description);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LinkedAttorneys()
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
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.LinkedAttorneys.ShouldNotBeNull();
            getResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            getResult.LinkedAttorneys[0].ShouldBeEqualTo(participantCreateRequest.LinkedAttorneys[0]);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FKAs()
        {
            // one_FKA
            {
                var model = new CreateBankruptcyDebtorReact.Request();
                Common.SetRequiredFields(model);

                model.FKAs = new List<string>
                {
                    "abc"
                };

                var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
                getResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
                getResult.FKAs.ShouldContainAll(model.FKAs);
            }
 
            // multiple_unique_FKAs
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
                var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
                getResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
                getResult.FKAs.ShouldContainAll(model.FKAs);
            }
 
            // duplicate_FKAs
            {
                var model = new CreateBankruptcyDebtorReact.Request();
                Common.SetRequiredFields(model);

                model.FKAs = new List<string>
                {
                    "abc",
                    "abc"
                };

                var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
                getResult.FKAs.Count.ShouldBeEqualTo(1);
                getResult.FKAs.ShouldContainAll(model.FKAs.Distinct());
            }
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_AKAs()
        {
            // one_AKA
            {
                var model = new CreateBankruptcyDebtorReact.Request();
                Common.SetRequiredFields(model);

                model.AKAs = new List<string>
                {
                    "abc"
                };

                var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
                getResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
                getResult.AKAs.ShouldContainAll(model.AKAs);
            }
 
            // multiple_unique_AKAs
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
                var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
                getResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
                getResult.AKAs.ShouldContainAll(model.AKAs);
            }
 
            // duplicate_AKAs
            {
                var model = new CreateBankruptcyDebtorReact.Request();
                Common.SetRequiredFields(model);

                model.AKAs = new List<string>
                {
                    "abc",
                    "abc"
                };

                var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
                getResult.AKAs.Count.ShouldBeEqualTo(1);
                getResult.AKAs.ShouldContainAll(model.AKAs.Distinct());
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.Email.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceType()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.ServiceType.Key.ShouldBeEqualTo("");
            getResult.ServiceType.Description.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.Phone.Number.ShouldBeEqualTo("");
            getResult.Phone.Extension.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            var model = new CreateBankruptcyDebtorReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyDebtorsReactControllerWrapper.Get(createResult.Id);
            getResult.Fax.Number.ShouldBeEqualTo("");
            getResult.Fax.Extension.ShouldBeEqualTo("");
        }
    }
}