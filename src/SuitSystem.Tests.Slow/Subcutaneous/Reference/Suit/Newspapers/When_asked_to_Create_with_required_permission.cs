using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Newspapers
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_Name__should_return_an_error_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousNewspapersControllerWrapper.Create(model, expectSuccess: false);
        }
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousNewspapersControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_invalid_County__should_return_an_error_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            model.County = new KeyAndDescriptionReactModel("x","");

            SubcutaneousNewspapersControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', NewspaperMap.NameMaxLength + 1);

            SubcutaneousNewspapersControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousNewspapersControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            SubcutaneousNewspapersControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_Address_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1212"
            };

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(model.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_CanDownloadLabel_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1212"
            };

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_Comment__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Comment = "woo";

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Comment.ShouldBeEqualTo(model.Comment);
        }

        [Test][Retry(2)]
        public void Given_ContactName__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.ContactName = "Bob";

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.ContactName.ShouldBeEqualTo(model.ContactName);
        }

        [Test][Retry(2)]
        public void Given_Email__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Email = "Bob@gmail.com";

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Email.ShouldBeEqualTo(model.Email);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "ext. 31"
            };

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Fax.ShouldNotBeNull();
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            // ReSharper disable once PossibleNullReferenceException
            createResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "ext. 31"
            };

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Phone.ShouldNotBeNull();
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            // ReSharper disable once PossibleNullReferenceException
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_County__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.County.Key.ShouldBeEqualTo(model.County.Key);
            createResult.County.Description.ShouldBeEqualTo(model.County.Description);
        }

        [Test][Retry(2)]
        public void Given_PublicationDay__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.PublicationDay = "Thursday";

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.PublicationDay.ShouldBeEqualTo(model.PublicationDay);
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_Id_field_on_the_Create_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNull();
            createResult.Id.Length.ShouldBeGreaterThan(0);
            createResult.Id.Contains("/").ShouldBeFalse();  // not ravendb id
        }
    }
}