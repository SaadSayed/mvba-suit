using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Participants
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyParticipantsReactController>(c => c.Create(null));
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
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
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SSN()
        {
            // SSN_and_ParticipantType_is_Debtor
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.Ssn = "444551231";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Ssn.ShouldNotBeNullOrEmpty();
            getResult.Ssn.ShouldBeEqualTo("xxx-xx-1231");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_CorporateTaxId()
        {
            // CorporateTaxId_and_ParticipantType_is_Debtor
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Debtor.Key;

            model.CorporateTaxId = "MVBA";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.CorporateTaxId.ShouldNotBeNullOrEmpty();
            getResult.CorporateTaxId.ShouldBeEqualTo(model.CorporateTaxId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            // Fax_and_ParticipantType_is_NOT_Debtor
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.Trustee.Key;

            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            getResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            getResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            // Phone_and_ParticipantType_is_NOT_Debtor
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = "Buyer"; // custom

            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            getResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            getResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_Email()
        {
            // Email_and_ParticipantType_is_NOT_Debtor
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);
            model.ParticipantType = BankruptcyParticipantType.USTrustee.Key;

            model.Email = "Bob@mvbalaw.com";

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceType()
        {
            // no_ServiceTypeKey
            {
                var model = new CreateBankruptcyParticipantReact.Request();
                Common.SetRequiredFields(model);

                var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Key);
                getResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Description);
            }
 
            // valid_ServiceTypeKey
            {
                var model = new CreateBankruptcyParticipantReact.Request();
                Common.SetRequiredFields(model);
                model.ParticipantType = BankruptcyParticipantType.Trustee.Key;

                model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;

                var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.ServiceType.Key.ShouldBeEqualTo(model.ServiceTypeKey);
                getResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.Fax.Description);
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ParticipantType()
        {
            // invalid_ParticipantType -- treated as custom
            {
                var model = new CreateBankruptcyParticipantReact.Request();
                Common.SetRequiredFields(model);
                model.ParticipantType = BankruptcyParticipantType.Trustee.Key + "x";

                var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.ParticipantType.Description.ShouldBeEqualTo(model.ParticipantType);
            }
 
            // valid_ParticipantType
            {
                var model = new CreateBankruptcyParticipantReact.Request();
                Common.SetRequiredFields(model);
                model.ParticipantType = BankruptcyParticipantType.USTrustee.Key;

                var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.ParticipantType.Key.ShouldBeEqualTo(model.ParticipantType);
            }

            // custom ParticipantType
            {
                var model = new CreateBankruptcyParticipantReact.Request();
                Common.SetRequiredFields(model);
                model.ParticipantType = "Foo";

                var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.ParticipantType.Description.ShouldBeEqualTo(model.ParticipantType);
            }
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LinkedAttorneys()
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
            var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.LinkedAttorneys.ShouldNotBeNull();
            getResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            getResult.LinkedAttorneys[0].ShouldBeEqualTo(participantCreateRequest.LinkedAttorneys[0]);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FKAs()
        {
            // one_FKA
            {
                var model = new CreateBankruptcyParticipantReact.Request();
                Common.SetRequiredFields(model);
                model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

                model.FKAs = new List<string>
                {
                    "abc"
                };

                var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
                getResult.FKAs.ShouldContainAll(model.FKAs);
            }
 
            // multiple_unique_FKAs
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
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.FKAs.Count.ShouldBeEqualTo(model.FKAs.Count);
                getResult.FKAs.ShouldContainAll(model.FKAs);
            }
 
            // duplicate_FKAs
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
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.FKAs.Count.ShouldBeEqualTo(1);
                getResult.FKAs.ShouldContainAll(model.FKAs.Distinct());
            }
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_AKAs()
        {
            // one_AKA
            {
                var model = new CreateBankruptcyParticipantReact.Request();
                Common.SetRequiredFields(model);
                model.ParticipantType = BankruptcyParticipantType.Debtor.Key; // required

                model.AKAs = new List<string>
                {
                    "abc"
                };

                var createResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
                getResult.AKAs.ShouldContainAll(model.AKAs);
            }
 
            // multiple_unique_AKAs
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
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.AKAs.Count.ShouldBeEqualTo(model.AKAs.Count);
                getResult.AKAs.ShouldContainAll(model.AKAs);
            }
 
            // duplicate_AKAs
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
                var getResult = SubcutaneousBankruptcyParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.AKAs.Count.ShouldBeEqualTo(1);
                getResult.AKAs.ShouldContainAll(model.AKAs.Distinct());
            }
        }
    }
}