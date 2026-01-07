using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.USAttorneys_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.USAttorneysReactController>(c => c.Create(null));
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<USAttorney>());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_empty_CourtDivision__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            model.CourtDivision = "";

            SubcutaneousUSAttorneysReactControllerWrapper.Create(model, expectSuccess: false);
        }
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_CourtDistrict__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.CourtDistrict = null;

            SubcutaneousUSAttorneysReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Address__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Address = null;

            SubcutaneousUSAttorneysReactControllerWrapper.Create(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_invalid_CourtDistrict__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            model.CourtDistrict = new KeyAndDescriptionReactModel(Guid.NewGuid().ToString(), "");

            SubcutaneousUSAttorneysReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_invalid_CourtDivision__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            model.CourtDivision = Guid.NewGuid().ToString();

            SubcutaneousUSAttorneysReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousUSAttorneysReactControllerWrapper.Create(model); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtDistrict()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            createResult.CourtDistrict.Key.ShouldBeEqualTo(model.CourtDistrict.Key);
            createResult.CourtDistrict.Description.ShouldBeEqualTo(model.CourtDistrict.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtDivision()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            createResult.CourtDivision.ShouldBeEqualTo(model.CourtDivision);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            createResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            createResult.CanDownloadLabel.ShouldBeTrue(); // because there's an address
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }
    }
}