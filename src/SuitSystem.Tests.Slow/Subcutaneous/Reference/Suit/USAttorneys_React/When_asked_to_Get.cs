using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.USAttorneys_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.USAttorneysReactController>(c => c.Create(null));
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<USAttorney>());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CourtDistrict()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUSAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.CourtDistrict.Key.ShouldBeEqualTo(createResult.CourtDistrict.Key);
            getResult.CourtDistrict.Description.ShouldBeEqualTo(createResult.CourtDistrict.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CourtDivision()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUSAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.CourtDivision.ShouldBeEqualTo(createResult.CourtDivision);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousUSAttorneysReactControllerWrapper.Get("a4", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Address()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var getResult = SubcutaneousUSAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.Address.ShouldBeEqualToAddress(model.Address);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CanDownloadLabel()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUSAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.CanDownloadLabel.ShouldBeTrue();
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);
            var getResult = SubcutaneousUSAttorneysReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }
    }
}