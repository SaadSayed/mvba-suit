using System.Collections.Generic;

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

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.CustomParticipants
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyCustomParticipantsReactController>(c => c.Create(null));
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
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
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Ssn()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Ssn.ShouldBeEqualTo("");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_CorporateTaxId()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.CorporateTaxId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            getResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            getResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            getResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            getResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            model.Email = "Bob@mvbalaw.com";

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success___should_populate_ServiceType()
        {
            // no service type key
            {
                var model = new CreateBankruptcyCustomParticipantReact.Request();
                Common.SetRequiredFields(model);

                var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.ServiceType.Key.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Key);
                getResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.GetDefault().Description);
            }

            // with service type key                
            {
                var model = new CreateBankruptcyCustomParticipantReact.Request();
                Common.SetRequiredFields(model);

                model.ServiceTypeKey = BankruptcyServiceType.Fax.Key;

                var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
                var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
                getResult.ServiceType.Key.ShouldBeEqualTo(model.ServiceTypeKey);
                getResult.ServiceType.Description.ShouldBeEqualTo(BankruptcyServiceType.Fax.Description);
            }
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_ParticipantType()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.ParticipantType.Key.ShouldBeEqualTo(BankruptcyParticipantType.Custom.Key);
            getResult.ParticipantType.Description.ShouldBeEqualTo(model.CustomParticipantType);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LinkedAttorneys()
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
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.LinkedAttorneys.ShouldNotBeNull();
            getResult.LinkedAttorneys.Count.ShouldBeEqualTo(1);
            getResult.LinkedAttorneys[0].ShouldBeEqualTo(participantCreateRequest.LinkedAttorneys[0]);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FKAs()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.FKAs.Count.ShouldBeEqualTo(0);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_AKAs()
        {
            var model = new CreateBankruptcyCustomParticipantReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyCustomParticipantsReactControllerWrapper.Get(createResult.Id);
            getResult.AKAs.Count.ShouldBeEqualTo(0);
        }
    }
}