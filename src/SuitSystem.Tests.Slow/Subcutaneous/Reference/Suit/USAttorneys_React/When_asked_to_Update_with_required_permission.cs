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

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.USAttorneys_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.USAttorneysReactController>(c => c.Create(null));
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<USAttorney>());
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            model.Id = "x";
            SubcutaneousUSAttorneysReactControllerWrapper.Update(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_CourtDistrict_is_changed__should_return_a_success_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var bankruptcyCourtModel = Common.CreateBankruptcyCourt(State.Texas);
            var court = IoCUtility.GetInstance<IMediator>().GetBankruptcyCourt(bankruptcyCourtModel.Id);
            court.Division = createResult.CourtDivision;

            createResult.CourtDistrict = new KeyAndDescriptionReactModel(bankruptcyCourtModel.District, "");

            var updated = SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult);
            updated.CourtDistrict.Key.ShouldBeEqualTo(createResult.CourtDistrict.Key);
            updated.CourtDistrict.Description.ShouldBeEqualTo(createResult.CourtDistrict.Key); // same
        }

        [Test][Retry(2)]
        public void Given_CourtDivision_is_changed__should_return_a_success_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var bankruptcyCourtModel = Common.CreateBankruptcyCourt(State.Texas);
            var court = IoCUtility.GetInstance<IMediator>().GetBankruptcyCourt(bankruptcyCourtModel.Id);
            court.District = createResult.CourtDistrict.Key;

            createResult.CourtDivision = bankruptcyCourtModel.Division;

            var updated = SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult);
            updated.CourtDivision.ShouldBeEqualTo(createResult.CourtDivision);
        }

        [Test][Retry(2)]
        public void Given_CourtDivision_is_changed_and_is_invalid__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            createResult.CourtDivision = Guid.NewGuid().ToString();

            SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_empty_CourtDivision__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            createResult.CourtDivision = "";
            SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false);

        }
        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_CourtDivision__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            createResult.CourtDivision = null;

            SubcutaneousUSAttorneysReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields_except_invalid_CourtDistrict__should_return_an_error_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            createResult.CourtDistrict = new KeyAndDescriptionReactModel(Guid.NewGuid().ToString(), "");

            SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult); // implicit
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Address()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult);
            updateResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult);
            updateResult.CanDownloadLabel.ShouldBeTrue(); // because there's an address
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtDistrict()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult);
            updateResult.CourtDistrict.Key.ShouldBeEqualTo(createResult.CourtDistrict.Key);
            updateResult.CourtDistrict.Description.ShouldBeEqualTo(createResult.CourtDistrict.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CourtDivision()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult);
            updateResult.CourtDivision.ShouldBeEqualTo(createResult.CourtDivision);
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousUSAttorneysReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
        }
    }
}