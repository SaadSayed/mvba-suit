using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<HoldsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_error_result()
        {
            var model = new HoldModel();

            SubcutaneousHoldsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_null_Name__should_return_an_error()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            model.Name = null;

            SubcutaneousHoldsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_empty_Name__should_return_an_error()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousHoldsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            model.Name = new string('x', HoldMap.NameMaxLength + 1);

            SubcutaneousHoldsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_HoldCode_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            model.HoldCode = new string('x', HoldMap.HoldCodeMaxLength + 1);

            SubcutaneousHoldsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Description_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            model.Description = new string('x', HoldMap.DescriptionMaxLength + 1);

            SubcutaneousHoldsControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_save_if_Name_is_null()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Name = null;

            SubcutaneousHoldsControllerWrapper.Create(model, "Name is required.", false);
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_save_if_Name_is_empty()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Name = "";

            SubcutaneousHoldsControllerWrapper.Create(model, NotificationExtensions.ReplaceTechiePhrases(PopulateHold.Error_NameIsRequired), false);
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_save_when_hold_with_same_Name_exists()
        {
            const string holdName = "Quarter Payment";
            TestObjects.GetOrCreateHold(holdName);

            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Name = holdName;

            SubcutaneousHoldsControllerWrapper.Create(model, PopulateHold.Error_TheHoldNameIsADuplicate, false);
        }

        [Test][Retry(2)]
        public void Should_NOT_be_able_to_save_when_hold_with_same_hold_code_exists()
        {
            const string holdCode = "Y";

            var hold = TestObjects.GetOrCreateHold(Guid.NewGuid().ToString());
            hold.HoldCode = holdCode;

            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = holdCode;

            SubcutaneousHoldsControllerWrapper.Create(model, PopulateHold.Error_TheHoldCodeIsADuplicate, false);
        }

        [Test][Retry(2)]
        public void Should_retain_name_after_save()
        {
            var name = "first-" + Guid.NewGuid();
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Name = name;

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(name);
        }

        [Test][Retry(2)]
        public void Should_retain_description_after_save()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.Description = "first";

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.Description.ShouldBeEqualTo(model.Description);
        }

        [Test][Retry(2)]
        public void Should_retain_hold_code_after_save()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "g";

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.HoldCode.ShouldBeEqualTo(model.HoldCode);
        }

        [Test][Retry(2)]
        public void Given_success__Should_assign_lowest_effective_priority_and_return_Priority()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            var holdListItems = SubcutaneousHoldsControllerWrapper.List();
            var match = holdListItems.First(x => x.Id == createResult.Id);
            createResult.Priority.ShouldBeEqualTo(match.Priority);
            createResult.Priority.ShouldNotBeEqualTo(0); // should not be zero
            var lowestEffective = holdListItems.OrderByDescending(x => x.Priority).First();
            createResult.Priority.ShouldBeEqualTo(lowestEffective.Priority); // should have lowest effective priority
        }

        [Test][Retry(2)]
        public void Should_retain_ReportingOnly_after_save()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.ReportingOnly = true;

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.ReportingOnly.ShouldBeEqualTo(model.ReportingOnly);
        }

        [Test][Retry(2)]
        public void Should_retain_IsDataload_after_save()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.HoldCode = "y";
            model.IsDataload = true;

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.IsDataload.ShouldBeEqualTo(model.IsDataload);
        }

        [Test][Retry(2)]
        public void Should_populate_Id()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.ReportingOnly = true;

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNull();
            createResult.Id.ShouldNotBeEmpty();
        }

        [Test][Retry(2)]
        public void Should_populate_Key()
        {
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);
            model.ReportingOnly = true;

            var createResult = SubcutaneousHoldsControllerWrapper.Create(model);
            var hold = IoCUtility.GetInstance<IMediator>().Send(new TryGetHoldById.Request(createResult.Id.ToInt32())).Result;
            // ReSharper disable once PossibleNullReferenceException
            hold.Key.ShouldNotBeNull();
            hold.Key.ShouldBeEqualTo(Hold.CreateKey(model.Name));
        }
    }
}