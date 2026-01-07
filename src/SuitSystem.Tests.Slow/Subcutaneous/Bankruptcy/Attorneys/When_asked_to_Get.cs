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
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_invalid_id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get("6", expectSuccess: false, expectedStatusCode: 404);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.ContactDetails.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_FirmName()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.FirmName = new string('x', BankruptcyAttorneyMap.FirmNameMaxLength);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.ContactDetails.FirmName.ShouldBeEqualTo(model.FirmName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Email()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            model.Email = "x@mvbalaw.com";

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.ContactDetails.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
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
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.ContactDetails.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            getResult.ContactDetails.Fax.Number.ShouldBeEqualTo(formatted.Number);
            getResult.ContactDetails.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            getResult.ContactDetails.Phone.Number.ShouldBeEqualTo(formatted.Number);
            getResult.ContactDetails.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ServiceTypeKey()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var serviceType = BankruptcyServiceType.Fax;
            model.ServiceTypeKey = serviceType.Key;

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.ServiceType.Key.ShouldBeEqualTo(model.ServiceTypeKey);
            getResult.ServiceType.Description.ShouldBeEqualTo(serviceType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Inactive()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.Inactive.ShouldBeFalse();

            var attorney = IoCUtility.GetInstance<IMediator>().GetBankruptcyAttorney(createResult.Id);
            attorney.Inactive = true;

            getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsProSe()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.IsProSe.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LinkedParticipants()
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
            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.LinkedParticipants.ShouldNotBeNull();
            getResult.LinkedParticipants.Count.ShouldBeEqualTo(1);
            getResult.LinkedParticipants[0].ShouldBeEqualTo(model.LinkedParticipants[0]);
        }

        [Test][Retry(2)]
        public void Given_success_and_the_Attorney_is_deactivated__should_set_Inactive_to_true()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);

            var attorney = IoCUtility.GetInstance<IMediator>().GetBankruptcyAttorney(createResult.Id);
            attorney.Inactive = true;

            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.Inactive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success_and_the_Attorney_is_active__should_set_Inactive_to_false()
        {
            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
            var attorney = IoCUtility.GetInstance<IMediator>().GetBankruptcyAttorney(createResult.Id);
            attorney.Inactive = false;

            var getResult = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.Inactive.ShouldBeFalse();
        }
    }
}