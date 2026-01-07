using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Clerks
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        private static ClerkModel Create(CreateClerk.Request model)
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Create(null));
            var createResult = SubcutaneousClerksControllerWrapper.Create(model);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Create(null));
            return createResult;
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model= new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);

            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousClerksControllerWrapper.Get("a4", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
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
            createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.CanDownloadLabel.ShouldBeTrue(); // has address
        }

        [Test][Retry(2)]
        public void Given_ClerkTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.ClerkType.Key.ShouldBeEqualTo(model.ClerkTypeKey);
            var clerkType = ClerkType.GetFor(model.ClerkTypeKey);
            getResult.ClerkType.Description.ShouldBeEqualTo(clerkType.Description);
        }

        [Test][Retry(2)]
        public void Given_CountyId__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.County.Key.ShouldBeEqualTo(createResult.County.Key);
            getResult.County.Description.ShouldBeEqualTo(createResult.County.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateLastUpdated()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.DateLastUpdated.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_LastUpdatedBy()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);

            var expected = new KeyAndDescriptionReactModel(IoCUtility.GetInstance<IMediator>().CurrentUser());
            getResult.LastUpdatedBy.ShouldNotBeNull();
            getResult.LastUpdatedBy.Key.ShouldBeEqualTo(expected.Key);
            getResult.LastUpdatedBy.Description.ShouldBeEqualTo(expected.Description);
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

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(model.Address.FormatUsingCommaSeparator());
        }

        [Test][Retry(2)]
        public void Given_CourtesyTitleTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.CourtesyTitleType.Key.ShouldBeEqualTo(model.CourtesyTitleTypeKey);
            var courtesyTitle = CourtesyTitleType.GetFor(model.CourtesyTitleTypeKey);
            getResult.CourtesyTitleType.Description.ShouldBeEqualTo(courtesyTitle.Description);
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

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            // ReSharper disable PossibleNullReferenceException
            getResult.Fax.ShouldBeEqualToPhone(createResult.Fax);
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

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            // ReSharper disable PossibleNullReferenceException
            getResult.Phone.Number.ShouldBeEqualTo(createResult.Phone.Number);
            // ReSharper restore PossibleNullReferenceException
            getResult.Phone.Extension.ShouldBeEqualTo(createResult.Phone.Extension);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_Name__should_populate_the_value_in_the_result()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var createResult = Create(model);
            var getResult = SubcutaneousClerksControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }
    }
}