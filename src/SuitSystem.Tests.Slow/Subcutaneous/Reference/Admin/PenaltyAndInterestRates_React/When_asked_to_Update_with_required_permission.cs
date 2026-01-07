using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private PenaltyAndInterestRateReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesReactController>(c => c.Create(null));
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EffectiveTaxYear__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.EffectiveTaxYear = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_InterestCalcType__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.InterestCalcType = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert_but_not_change_the_item()
        {
            var original = _saved.Name;
            _saved.Name += "x";

            // name cannot be changed after creation
            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(original);
        }

        [Test][Retry(2)]
        public void Given_EffectiveTaxYear_is_changed__should_return_a_success_alert()
        {
            _saved.EffectiveTaxYear = Accounts.WorkOrders.Common.GetRandomYear();

            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.EffectiveTaxYear.ShouldBeEqualTo(_saved.EffectiveTaxYear);
        }


        [Test][Retry(2)]
        public void Given_PenaltyMonthlyRate_is_changed__should_populate_the_model()
        {
            _saved.PenaltyMonthlyRate = 0.01m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.PenaltyMonthlyRate.ShouldBeEqualTo(_saved.PenaltyMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_PenaltyMaxRate_is_changed__should_populate_the_model()
        {
            _saved.PenaltyMaxRate = 0.12m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.PenaltyMaxRate.ShouldBeEqualTo(_saved.PenaltyMaxRate);
        }

        [Test][Retry(2)]
        public void Given_PenaltyRateOffset_is_changed__should_populate_the_model()
        {
            _saved.PenaltyRateOffset = 0.05m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.PenaltyRateOffset.ShouldBeEqualTo(_saved.PenaltyRateOffset);
        }

        [Test][Retry(2)]
        public void Given_InterestCalcType_is_changed__should_populate_the_model()
        {
            var temp = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(temp);
            _saved.InterestCalcType = temp.InterestCalcType;

            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.InterestCalcType.Key.ShouldBeEqualTo(_saved.InterestCalcType.Key);
            updated.InterestCalcType.Description.ShouldBeEqualTo(_saved.InterestCalcType.Description);
        }

        [Test][Retry(2)]
        public void Given_OldInterestMonthlyRate_is_changed__should_populate_the_model()
        {
            _saved.OldInterestMonthlyRate = 0.005m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.OldInterestMonthlyRate.ShouldBeEqualTo(_saved.OldInterestMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_NewInterestMonthlyRate_is_changed__should_populate_the_model()
        {
            _saved.NewInterestMonthlyRate = 0.005m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updated.NewInterestMonthlyRate.ShouldBeEqualTo(_saved.NewInterestMonthlyRate);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_EffectiveTaxYear_before_MinDateYear__should_return_an_error_alert()
        {
            _saved.EffectiveTaxYear = (SuitSystem.Core.Constants.Years.MinDateYear - 1).ToString();
            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_item_with_EffectiveTaxYear_after_MaxDateYear__should_return_an_error_alert()
        {
            _saved.EffectiveTaxYear = (SuitSystem.Core.Constants.Years.MaxDateYear + 1).ToString();

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.Id.ShouldBeEqualTo(_saved.Id);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CalculateFees()
        {
            _saved.CalculateFees = true;
            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.CalculateFees.ShouldBeEqualTo(_saved.CalculateFees);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.Name.ShouldBeEqualTo(_saved.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EffectiveTaxYear()
        {
            _saved.EffectiveTaxYear = Accounts.WorkOrders.Common.GetRandomYear();

            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.EffectiveTaxYear.ShouldBeEqualTo(_saved.EffectiveTaxYear);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_InterestCalcType()
        {
            var temp = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(temp);
            _saved.InterestCalcType = temp.InterestCalcType;

            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.InterestCalcType.Key.ShouldBeEqualTo(_saved.InterestCalcType.Key);
            updateResult.InterestCalcType.Description.ShouldBeEqualTo(_saved.InterestCalcType.Description);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PenaltyMonthlyRate()
        {
            _saved.PenaltyMonthlyRate = new Random().NextDouble().ToString();

            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.PenaltyMonthlyRate.ShouldBeEqualTo(_saved.PenaltyMonthlyRate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PenaltyMaxRate()
        {
            _saved.PenaltyMaxRate = new Random().NextDouble().ToString();

            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.PenaltyMaxRate.ShouldBeEqualTo(_saved.PenaltyMaxRate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_PenaltyRateOffset()
        {
            _saved.PenaltyRateOffset = new Random().NextDouble().ToString();

            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.PenaltyRateOffset.ShouldBeEqualTo(_saved.PenaltyRateOffset);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_OldInterestMonthlyRate()
        {
            _saved.OldInterestMonthlyRate = new Random().NextDouble().ToString();

            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.OldInterestMonthlyRate.ShouldBeEqualTo(_saved.OldInterestMonthlyRate);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_NewInterestMonthlyRate()
        {
            _saved.NewInterestMonthlyRate = new Random().NextDouble().ToString();

            var updateResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(_saved);
            updateResult.NewInterestMonthlyRate.ShouldBeEqualTo(_saved.NewInterestMonthlyRate);
        }
    }
}