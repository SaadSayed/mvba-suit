using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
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
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateClerk.Request();

            SubcutaneousClerksControllerWrapper.Create(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousClerksControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_County__should_return_an_error_alert()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            model.CountyKey = "";

            SubcutaneousClerksControllerWrapper.Create(model, expectSuccess:false);

        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            model.Name = new string('x', ClerkMap.NameMaxLength + 1);

            SubcutaneousClerksControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousClerksControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeFalse(); // no address

            model.Address = new RequestUsAddressModel
            {
                Street = "700 Jeffrey Way",
                City = "Round Rock",
                StateKey = "TX",
                ZipCode = "78665"
            };

            var county = TestObjects.NewCounty;
            model.CountyKey = county.Key;
            model.ClerkTypeKey = ClerkType.CountyClerk.Key;
            createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_ClerkTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.ClerkType.Key.ShouldBeEqualTo(model.ClerkTypeKey);
            var clerkType = ClerkType.GetFor(model.ClerkTypeKey);
            createResult.ClerkType.Description.ShouldBeEqualTo(clerkType.Description);
        }

        [Test][Retry(2)]
        public void Given_CountyId__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(createResult.County.Key);
            createResult.County.Key.ShouldBeEqualTo(county.Key);
            createResult.County.Description.ShouldBeEqualTo(county.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.DateLastUpdated.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var expected = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            createResult.LastUpdatedBy.ShouldNotBeNull();
            createResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            createResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);
            model.Address = new RequestUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                StateKey = "TX",
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(model.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_CourtesyTitleTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.CourtesyTitleType.Key.ShouldBeEqualTo(model.CourtesyTitleTypeKey);
            var courtesyTitle = CourtesyTitleType.GetFor(model.CourtesyTitleTypeKey);
            createResult.CourtesyTitleType.Description.ShouldBeEqualTo(courtesyTitle.Description);
        }

        [Test][Retry(2)]
        public void Given_Fax__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);
            model.Fax = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Fax)).Result;
            // ReSharper disable once PossibleNullReferenceException
            createResult.Fax.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Fax.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_Phone__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);
            model.Phone = new RequestPhoneModel
            {
                Number = "512 555 1212",
                Extension = "x 34"
            };

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            var formatted = IoCUtility.GetInstance<IMediator>().Send(new ConvertToPhone.Request(model.Phone)).Result;
            // ReSharper disable once PossibleNullReferenceException
            createResult.Phone.Number.ShouldBeEqualTo(formatted.Number);
            createResult.Phone.Extension.ShouldBeEqualTo(formatted.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }
    }
}