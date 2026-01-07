using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    [TestFixture]
    public class When_asked_to_Get_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<HoldsController>(c => c.Get(null));
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error()
        {
            const string holdId = "99";
            SubcutaneousHoldsControllerWrapper.Get(holdId, Alert.GetIdInvalidForTypeAlert<Hold>(holdId).Text,  false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saveResult = SubcutaneousHoldsControllerWrapper.Create(model);

            var getResult = SubcutaneousHoldsControllerWrapper.Get(saveResult.Id);
            getResult.Name.ShouldNotBeNull();
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Description__should_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Description = "z";

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            var getResult = SubcutaneousHoldsControllerWrapper.Get(saved.Id);
            getResult.Description.ShouldNotBeNull();
            getResult.Description.ShouldBeEqualTo(model.Description);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_HoldCode__should_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "z";

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            var getResult = SubcutaneousHoldsControllerWrapper.Get(saved.Id);
            getResult.HoldCode.ShouldNotBeNull();
            getResult.HoldCode.ShouldBeEqualTo(model.HoldCode);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_assign_lowest_effective_priority_and_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            var getResult = SubcutaneousHoldsControllerWrapper.Get(saved.Id);
            var lowest = SubcutaneousHoldsControllerWrapper.List().OrderByDescending(x => x.Priority).First();
            getResult.Priority.ShouldBeEqualTo(lowest.Priority);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_ReportingOnly__should_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.ReportingOnly = true;

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            var getResult = SubcutaneousHoldsControllerWrapper.Get(saved.Id);
            getResult.ReportingOnly.ShouldBeEqualTo(model.ReportingOnly);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_IsDataload_and_HoldCode_is_unique__should_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.IsDataload = true;
            model.HoldCode = "1";

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            var getResult = SubcutaneousHoldsControllerWrapper.Get(saved.Id);
            getResult.IsDataload.ShouldBeEqualTo(model.IsDataload);
        }

        [Test][Retry(2)]
        public void Given_hold_exists__should_populate_Id()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            var getResult = SubcutaneousHoldsControllerWrapper.Get(saved.Id);
            getResult.Id.ShouldNotBeNull();
            getResult.Id.ShouldBeEqualTo(saved.Id);
        }

        [Test][Retry(2)]
        public void Given_hold_exists__should_be_able_to_Get_by_id()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            var getResult = SubcutaneousHoldsControllerWrapper.Get(saved.Id);
            getResult.ShouldNotBeNull();
        }
    }
}