using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Name = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_InterestCalcType__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.InterestCalcType = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EffectiveTaxYear__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.EffectiveTaxYear = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_EffectiveTaxYear_before_MinDateYear__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            model.EffectiveTaxYear = (SuitSystem.Core.Constants.Years.MinDateYear - 1).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_EffectiveTaxYear_after_MaxDateYear__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            model.EffectiveTaxYear = (SuitSystem.Core.Constants.Years.MaxDateYear + 1).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', PenaltyAndInterestRateMap.NameMaxLength + 1);

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_PenaltyMonthlyRate_below_zero__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMonthlyRate = (-0.001).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_NewInterestMonthlyRate_below_zero__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.NewInterestMonthlyRate = (-0.001).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_OldInterestMonthlyRate_below_zero__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.OldInterestMonthlyRate = (-0.001).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_PenaltyMaxRate_below_zero__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMaxRate = (-0.001).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_PenaltyRateOffset_below_zero__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyRateOffset = (-0.001).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_PenaltyMonthlyRate_greater_than_1__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMonthlyRate = (1 + new Random().NextDouble()).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_NewInterestMonthlyRate_greater_than_1__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.NewInterestMonthlyRate = (1 + new Random().NextDouble()).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_OldInterestMonthlyRate_greater_than_1__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.OldInterestMonthlyRate = (1 + new Random().NextDouble()).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_PenaltyMaxRate_greater_than_1__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMaxRate = (1 + new Random().NextDouble()).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_PenaltyRateOffset_greater_than_1__should_return_an_error_alert()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyRateOffset = (1 + new Random().NextDouble()).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CalculateFees()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.CalculateFees.ShouldBeEqualTo(model.CalculateFees);

            model.CalculateFees = true;
            model.Name = Guid.NewGuid().ToString();
            createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.CalculateFees.ShouldBeEqualTo(model.CalculateFees);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EffectiveTaxYear()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.EffectiveTaxYear.ShouldBeEqualTo(model.EffectiveTaxYear);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_InterestCalcType()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.InterestCalcType.Key.ShouldBeEqualTo(model.InterestCalcType.Key);
            createResult.InterestCalcType.Description.ShouldBeEqualTo(model.InterestCalcType.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PenaltyMonthlyRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMonthlyRate = new Random().NextDouble().ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.PenaltyMonthlyRate.ShouldBeEqualTo(model.PenaltyMonthlyRate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PenaltyMaxRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMaxRate = new Random().NextDouble().ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.PenaltyMaxRate.ShouldBeEqualTo(model.PenaltyMaxRate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PenaltyRateOffset()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyRateOffset = new Random().NextDouble().ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.PenaltyRateOffset.ShouldBeEqualTo(model.PenaltyRateOffset);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_OldInterestMonthlyRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.OldInterestMonthlyRate = new Random().NextDouble().ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.OldInterestMonthlyRate.ShouldBeEqualTo(model.OldInterestMonthlyRate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NewInterestMonthlyRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.NewInterestMonthlyRate = new Random().NextDouble().ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            createResult.NewInterestMonthlyRate.ShouldBeEqualTo(model.NewInterestMonthlyRate);
        }
    }
}