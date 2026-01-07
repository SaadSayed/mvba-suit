using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var lawOfficers = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<LawOfficer>();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(lawOfficers);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);

            createResult.Address = new ReactUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665"
            };

            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.DateLastUpdated.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            var currentUser = IoCUtility.GetInstance<IMediator>().CurrentUser();
            var expected = new KeyAndDescriptionReactModel(currentUser);
            updateResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            updateResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.Address.ShouldBeEqualToAddress(createResult.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Fax)).Result;
            updateResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            updateResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Name = "Bob";
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.Name.ShouldBeEqualTo(createResult.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactName()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.ContactName = "Bob";
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.ContactName.ShouldBeEqualTo(createResult.ContactName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeputyName()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.DeputyName = "Mary";
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.DeputyName.ShouldBeEqualTo(createResult.DeputyName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Comment()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Comment = "Call Mary";
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.Comment.ShouldBeEqualTo(createResult.Comment);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsServiceOfficer()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.IsServiceOfficer = true;
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.IsServiceOfficer.ShouldBeEqualTo(createResult.IsServiceOfficer);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PrecinctNumber()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.PrecinctNumber.ShouldBeEqualTo(model.PrecinctNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LawOfficerType()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.LawOfficerType.Key.ShouldBeEqualTo(model.LawOfficerType.Key);
            updateResult.LawOfficerType.Description.ShouldBeEqualTo(model.LawOfficerType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_County()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            updateResult.County.Key.ShouldBeEqualTo(model.County.Key);
            updateResult.County.Description.ShouldBeEqualTo(model.County.Description);
        }
    }
}