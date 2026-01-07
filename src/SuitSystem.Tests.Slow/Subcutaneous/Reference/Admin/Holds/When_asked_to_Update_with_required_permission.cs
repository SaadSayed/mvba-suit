using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.HoldsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_save_if_Name_is_null()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.Name = null;

            SubcutaneousHoldsControllerWrapper.Update(createResult, PopulateHold.Error_NameIsRequired, false);
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_save_if_Name_is_empty()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.Name = "";

            SubcutaneousHoldsControllerWrapper.Update(createResult, NotificationExtensions.ReplaceTechiePhrases(PopulateHold.Error_NameIsRequired), false);
        }

        [Test][Retry(2)]
        public void Should_be_able_to_change_name()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "e";
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.Name = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousHoldsControllerWrapper.Update(createResult);
            updateResult.Name.ShouldBeEqualTo(createResult.Name);
        }

        [Test][Retry(2)]
        public void Should_be_able_to_change_description()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Name = Guid.NewGuid().ToString();
            model.HoldCode = Guid.NewGuid().ToString();

            model.Description = "first";
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.Description = "second";

            var updateResult = SubcutaneousHoldsControllerWrapper.Update(createResult);
            updateResult.Description.ShouldBeEqualTo(createResult.Description);
        }

        [Test][Retry(2)]
        public void Should_be_able_to_change_hold_code()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "f";
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.HoldCode = "z";

            var updateResult = SubcutaneousHoldsControllerWrapper.Update(createResult);
            updateResult.HoldCode.ShouldBeEqualTo(createResult.HoldCode);
        }

        [Test][Retry(2)]
        public void Should_be_able_to_change_ReportingOnly()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "t";
            model.ReportingOnly = false;
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.ReportingOnly = true;

            var updateResult = SubcutaneousHoldsControllerWrapper.Update(createResult);
            updateResult.ReportingOnly.ShouldBeEqualTo(createResult.ReportingOnly);
        }

        [Test][Retry(2)]
        public void Should_be_able_to_change_IsDataload()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "q";
            model.IsDataload = false;
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.IsDataload = true;

            var updateResult = SubcutaneousHoldsControllerWrapper.Update(createResult);
            updateResult.IsDataload.ShouldBeEqualTo(createResult.IsDataload);
        }

        [Test][Retry(2)]
        public void Should_populate_Id()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "w";
            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            var updateResult = SubcutaneousHoldsControllerWrapper.Update(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test][Retry(2)]
        public void Given_hold_exists__should_be_able_to_Update_by_id()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.HoldCode = "d";
            var getResult = SubcutaneousHoldsControllerWrapper.Update(createResult);
            getResult.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_empty_Name__should_return_an_error_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.Name = "";

            SubcutaneousHoldsControllerWrapper.Update(saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_null_Name__should_return_an_error()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.Name = null;

            SubcutaneousHoldsControllerWrapper.Update(saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = Guid.NewGuid().ToString();

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.Name += "x";

            var updated = SubcutaneousHoldsControllerWrapper.Update(saved);
            updated.Name.ShouldBeEqualTo(saved.Name);
        }

        [Test][Retry(2)]
        public void Given_HoldCode_is_changed__should_return_a_success_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.HoldCode += "x";

            var updated = SubcutaneousHoldsControllerWrapper.Update(saved);
            updated.HoldCode.ShouldBeEqualTo(saved.HoldCode);
        }

        [Test][Retry(2)]
        public void Given_Description_is_changed__should_return_a_success_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.Description += "x";

            var updated = SubcutaneousHoldsControllerWrapper.Update(saved);
            updated.Description.ShouldBeEqualTo(saved.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_return_Priority()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Name = Guid.NewGuid().ToString();
            model.HoldCode = Guid.NewGuid().ToString();

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);

            var updated = SubcutaneousHoldsControllerWrapper.Update(saved);
            updated.Priority.ShouldBeEqualTo(saved.Priority);
        }

        [Test][Retry(2)]
        public void Given_ReportingOnly_is_changed__should_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Name = Guid.NewGuid().ToString();
            model.HoldCode = Guid.NewGuid().ToString();

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.ReportingOnly = true;

            var updated = SubcutaneousHoldsControllerWrapper.Update(saved);
            updated.ReportingOnly.ShouldBeEqualTo(saved.ReportingOnly);
        }

        [Test][Retry(2)]
        public void Given_IsDataload_is_changed__should_populate_the_model()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.IsDataload = true;
            saved.HoldCode = "1";

            var updated = SubcutaneousHoldsControllerWrapper.Update(saved);
            updated.IsDataload.ShouldBeEqualTo(saved.IsDataload);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.Name = new string('x', HoldMap.NameMaxLength + 1);

            SubcutaneousHoldsControllerWrapper.Update(saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_HoldCode_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.HoldCode = new string('x', HoldMap.HoldCodeMaxLength + 1);

            SubcutaneousHoldsControllerWrapper.Update(saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Description_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saved = SubcutaneousHoldsControllerWrapper.Create(model);
            saved.Description = new string('x', HoldMap.DescriptionMaxLength + 1);
            SubcutaneousHoldsControllerWrapper.Update(saved, expectSuccess:false);
        }
    }
}