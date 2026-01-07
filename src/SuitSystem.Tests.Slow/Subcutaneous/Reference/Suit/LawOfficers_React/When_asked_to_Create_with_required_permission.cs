using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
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
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Name = null;

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_County__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.County = null;

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_LawOfficerType__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.LawOfficerType = null;

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', LawOfficerMap.NameMaxLength + 1);

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeFalse(); // no address

            model.Address = new ReactUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665"
            };

            var county = TestObjects.NewCounty;
            model.County = new KeyAndDescriptionReactModel(county);
            model.LawOfficerType = new KeyAndDescriptionReactModel(LawOfficerType.Constable);
            createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LawOfficerTypey()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.LawOfficerType.Key.ShouldBeEqualTo(model.LawOfficerType.Key);
            createResult.LawOfficerType.Description.ShouldBeEqualTo(model.LawOfficerType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_County()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(createResult.County.Key);
            var expected = new KeyAndDescriptionReactModel(county);
            createResult.County.Key.ShouldBeEqualTo(expected.Key);
            createResult.County.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.DateLastUpdated.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            var currentUser = IoCUtility.GetInstance<IMediator>().CurrentUser();
            var expected = new KeyAndDescriptionReactModel(currentUser);
            createResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            createResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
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
            createResult.Address.ShouldBeEqualToAddress(model.Address);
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
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            createResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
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
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PrecinctNumber()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.PrecinctNumber = "85";

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.PrecinctNumber.ShouldBeEqualTo(model.PrecinctNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ContactName()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.ContactName = "Bob";

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.ContactName.ShouldBeEqualTo(model.ContactName);
        }

        [Test]
        [Retry(2)]
        public void Given_ContactName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            model.ContactName = new string('x', LawOfficerMap.ContactNameMaxLength + 1);

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DeputyName()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.DeputyName = "Mary";

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.DeputyName.ShouldBeEqualTo(model.DeputyName);
        }

        [Test]
        [Retry(2)]
        public void Given_DeputyName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            model.DeputyName = new string('x', LawOfficerMap.DeputyNameMaxLength + 1);

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Comment()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.Comment = "Call Mary";

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.Comment.ShouldBeEqualTo(model.Comment);
        }

        [Test]
        [Retry(2)]
        public void Given_Comment_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            model.Comment = new string('x', LawOfficerMap.CommentMaxLength + 1);

            SubcutaneousLawOfficersReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsServiceOfficer()
        {
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);
            model.IsServiceOfficer = true;

            var createResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            createResult.IsServiceOfficer.ShouldBeEqualTo(model.IsServiceOfficer);
        }
    }
}