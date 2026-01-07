using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Newspapers
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        private NewspaperModel _saveResult;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            _saveResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            _saveResult.Name.ShouldNotBeNull();
            _saveResult.Name.ShouldBeEqualTo(model.Name);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var saved = SubcutaneousNewspapersControllerWrapper.Get(_saveResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(_saveResult.Name);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousNewspapersControllerWrapper.Get("a4", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_Address_on_the_Get_result()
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

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));

            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(model.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_CanDownloadLabel_on_the_Get_result()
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

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_Comment__should_populate_the_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Comment = "woo";

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.Comment.ShouldBeEqualTo(createResult.Comment);
        }

        [Test][Retry(2)]
        public void Given_ContactName__should_populate_the_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.ContactName = "Bob";

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.ContactName.ShouldBeEqualTo(createResult.ContactName);
        }

        [Test][Retry(2)]
        public void Given_Email__should_populate_the_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Email = "Bob@gmail.com";

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.Email.ShouldBeEqualTo(createResult.Email);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "ext. 31"
            };

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.Fax.ShouldNotBeNull();
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Fax)).Result;
            // ReSharper disable once PossibleNullReferenceException
            getResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            getResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "ext. 31"
            };

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.Phone.ShouldNotBeNull();
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            // ReSharper disable once PossibleNullReferenceException
            getResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            getResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_County__should_populate_the_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.County.Key.ShouldBeEqualTo(model.County.Key);
            getResult.County.Description.ShouldBeEqualTo(model.County.Description);
        }

        [Test][Retry(2)]
        public void Given_PublicationDay__should_populate_the_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);
            model.PublicationDay = "Thursday";

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.PublicationDay.ShouldBeEqualTo(model.PublicationDay);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_Id_field_on_the_Get_result()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var createResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
            var getResult = SubcutaneousNewspapersControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }
    }
}