using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Clerks
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private ClerkModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var clerks = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Clerk>();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(clerks);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Create(null));
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousClerksControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousClerksControllerWrapper.Update(new ClerkModel{Id = "x"}, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            _saved.Name = "";

            SubcutaneousClerksControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_County__should_NOT_return_an_error_alert()
        {
            // because county can't be changed later
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.County = null;

            SubcutaneousClerksControllerWrapper.Update(_saved, expectSuccess:true);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.Name += "x";

            var updateResult = SubcutaneousClerksControllerWrapper.Update(_saved);
            updateResult.Name.ShouldBeEqualTo(_saved.Name);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Name = new string('x', ClerkMap.NameMaxLength + 1);

            SubcutaneousClerksControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_only_contains_spaces__should_return_an_error_alert()
        {
            _saved.Name = " ";

            SubcutaneousClerksControllerWrapper.Update(_saved, "Name is required.", false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);

            createResult.Address = new ReactUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665"
            };

            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            updateResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }
        
        [Test][Retry(2)]
        public void Given_CountyId_changes__should_NOT_change_the_clerk()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var valueBefore = createResult.County;
            createResult.County = new KeyAndDescriptionReactModel(TestObjects.NewCounty);
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            updateResult.County.Key.ShouldBeEqualTo(valueBefore.Key); // original
            updateResult.County.Description.ShouldBeEqualTo(valueBefore.Description); // original
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            updateResult.DateLastUpdated.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);

            var expected = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            updateResult.LastUpdatedBy.ShouldNotBeNull();
            updateResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            updateResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.Address = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            updateResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(createResult.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_CourtesyTitleTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.CourtesyTitleType = new KeyAndDescriptionReactModel(CourtesyTitleType.GetAll().First(x => x.Key != model.CourtesyTitleTypeKey));
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            updateResult.CourtesyTitleType.Key.ShouldBeEqualTo(createResult.CourtesyTitleType.Key);
            updateResult.CourtesyTitleType.Description.ShouldBeEqualTo(createResult.CourtesyTitleType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ClerkType_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            updateResult.ClerkType.Key.ShouldBeEqualTo(model.ClerkTypeKey);
            var clerkType = ClerkType.GetFor(model.ClerkTypeKey);
            updateResult.ClerkType.Description.ShouldBeEqualTo(clerkType.Description);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.Fax = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Fax)).Result;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.Phone = new ReactPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(createResult.Phone)).Result;
            // ReSharper disable once PossibleNullReferenceException
            updateResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            updateResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var updateResult = SubcutaneousClerksControllerWrapper.Update(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }
    }
}