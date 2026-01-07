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
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private NewspaperModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousNewspapersControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Id = "x";
            SubcutaneousNewspapersControllerWrapper.Update(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_Name__should_return_an_error_alert()
        {
            _saved.Name = "";

            SubcutaneousNewspapersControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            _saved.Name = "";

            SubcutaneousNewspapersControllerWrapper.Update(_saved, expectSuccess: false);
        }


        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.Name += "x";

            var updated = SubcutaneousNewspapersControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(_saved.Name);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Name = new string('x', NewspaperMap.NameMaxLength + 1);

            SubcutaneousNewspapersControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_only_contains_Spaces__should_return_an_error_alert()
        {
            _saved.Name = " ";

            SubcutaneousNewspapersControllerWrapper.Update(_saved, expectSuccess: false);
        }


        [Test][Retry(2)]
        public void Given_Address__should_populate_Address_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1212"
            };
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(createResult.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_CanDownloadLabel_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1212"
            };
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_Comment__should_populate_the_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Comment = "woo";
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.Comment.ShouldBeEqualTo(createResult.Comment);
        }

        [Test][Retry(2)]
        public void Given_ContactName__should_populate_the_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.ContactName = "Bob";
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.ContactName.ShouldBeEqualTo(createResult.ContactName);
        }

        [Test][Retry(2)]
        public void Given_Email__should_populate_the_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Email = "Bob@gmail.com";
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.Email.ShouldBeEqualTo(createResult.Email);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "ext. 31"
            };
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.Fax.ShouldNotBeNull();
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Fax)).Result;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "ext. 31"
            };
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.Phone.ShouldNotBeNull();
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_County__should_populate_the_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.County.Key.ShouldBeEqualTo(model.County.Key);
            updateResult.County.Description.ShouldBeEqualTo(model.County.Description);
        }

        [Test][Retry(2)]
        public void Given_PublicationDay__should_populate_the_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            createResult.PublicationDay = "Thursday";
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.PublicationDay.ShouldBeEqualTo(createResult.PublicationDay);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_Id_field_on_the_Update_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            var updateResult = SubcutaneousNewspapersControllerWrapper.Update(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
        }
    }
}