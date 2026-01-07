using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_Angular
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private PenaltyAndInterestRateAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesController>(c => c.New());
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EffectiveTaxYear__should_return_an_error_alert()
        {
            _saved.EffectiveTaxYear = 0;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_InterestCalcType__should_return_an_error_alert()
        {
            _saved.InterestCalcType.SelectedValue = null;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert_but_not_change_the_item()
        {
            var original = _saved.Name;
            _saved.Name += "x";

            // name cannot be changed after creation
            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(original);
        }

        [Test][Retry(2)]
        public void Given_EffectiveTaxYear_is_changed__should_return_a_success_alert()
        {
            _saved.EffectiveTaxYear += 1;

            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.EffectiveTaxYear.ShouldBeEqualTo(_saved.EffectiveTaxYear);
        }


        [Test][Retry(2)]
        public void Given_PenaltyMonthlyRate_is_changed__should_populate_the_model()
        {
            _saved.PenaltyMonthlyRate = 0.01m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.PenaltyMonthlyRate.ShouldBeEqualTo(_saved.PenaltyMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_PenaltyMaxRate_is_changed__should_populate_the_model()
        {
            _saved.PenaltyMaxRate = 0.12m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.PenaltyMaxRate.ShouldBeEqualTo(_saved.PenaltyMaxRate);
        }

        [Test][Retry(2)]
        public void Given_PenaltyRateOffset_is_changed__should_populate_the_model()
        {
            _saved.PenaltyRateOffset = 0.05m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.PenaltyRateOffset.ShouldBeEqualTo(_saved.PenaltyRateOffset);
        }

        [Test][Retry(2)]
        public void Given_InterestCalcType_is_changed__should_populate_the_model()
        {
            _saved.InterestCalcType.SelectedValue = GetInterestCalcTypesDropDownList.GetItem(InterestCalcType.Compound);

            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.InterestCalcType.ShouldNotBeNull();
            updated.InterestCalcType.SelectedValue?.Key.ShouldBeEqualTo(_saved.InterestCalcType.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_OldInterestMonthlyRate_is_changed__should_populate_the_model()
        {
            _saved.OldInterestMonthlyRate = 0.005m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.OldInterestMonthlyRate.ShouldBeEqualTo(_saved.OldInterestMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_NewInterestMonthlyRate_is_changed__should_populate_the_model()
        {
            _saved.NewInterestMonthlyRate = 0.005m.ToString();

            var updated = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Update(_saved);
            updated.NewInterestMonthlyRate.ShouldBeEqualTo(_saved.NewInterestMonthlyRate);
        }
    }
}