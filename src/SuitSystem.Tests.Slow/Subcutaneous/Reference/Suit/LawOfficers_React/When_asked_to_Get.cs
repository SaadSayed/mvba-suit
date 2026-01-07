using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersReactController>(c => c.Create(null));
            var lawOfficers = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<LawOfficer>();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(lawOfficers);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_Name()
        {
            var model= new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);

            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeFalse(); // no address

            createResult.Address = new ReactUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665"
            };

            SubcutaneousLawOfficersReactControllerWrapper.Update(createResult);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LawOfficerType()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.LawOfficerType.Key.ShouldBeEqualTo(model.LawOfficerType.Key);
            getResult.LawOfficerType.Description.ShouldBeEqualTo(model.LawOfficerType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_County()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(getResult.County.Key);
            var expected = new KeyAndDescriptionReactModel(county);
            getResult.County.Key.ShouldBeEqualTo(expected.Key);
            getResult.County.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.DateLastUpdated.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            var currentUser = IoCUtility.GetInstance<IMediator>().CurrentUser();
            var expected = new KeyAndDescriptionReactModel(currentUser);
            getResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            getResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Fax()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.Fax.ShouldBeEqualToPhone(createResult.Fax);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Phone()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.Phone.ShouldBeEqualToPhone(createResult.Phone);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PrecinctNumber()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.PrecinctNumber = new Random().Next(1, 50).ToString();

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.PrecinctNumber.ShouldBeEqualTo(model.PrecinctNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Comment()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.Comment = "yes";

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.Comment.ShouldBeEqualTo(model.Comment);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeputyName()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.DeputyName = "Bob";

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.DeputyName.ShouldBeEqualTo(model.DeputyName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactName()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.ContactName = "Bob";

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.ContactName.ShouldBeEqualTo(model.ContactName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsServiceOfficer()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.IsServiceOfficer = true;

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var getResult = SubcutaneousLawOfficersReactControllerWrapper.Get(createResult.Id);
            getResult.IsServiceOfficer.ShouldBeEqualTo(model.IsServiceOfficer);
        }
    }
}