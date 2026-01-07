using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);

            var saved = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Edit(saveResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(model.Name);
            saved.EffectiveTaxYear.ShouldBeEqualTo(model.EffectiveTaxYear);
            saved.InterestCalcType.SelectedValue?.Key.ShouldBeEqualTo(model.InterestCalcType.SelectedValue?.Key);
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_except_Name__should_return_an_error()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.Name = null;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_except_EffectiveTaxYear__should_return_an_error()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.EffectiveTaxYear = 0;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_except_InterestCalcType__should_return_an_error()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.InterestCalcType.SelectedValue = null;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_and_PenaltyMonthlyRate__should_populate_the_model()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.PenaltyMonthlyRate = 0.01m.ToString();

            var saved = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);
            saved.PenaltyMonthlyRate.ShouldBeEqualTo(model.PenaltyMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_and_PenaltyMaxRate__should_populate_the_model()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.PenaltyMaxRate = 0.12m.ToString();

            var saved = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);
            saved.PenaltyMaxRate.ShouldBeEqualTo(model.PenaltyMaxRate);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_PenaltyRateOffset__should_populate_the_model()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.PenaltyRateOffset = 0.05m.ToString();

            var saved = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);
            saved.PenaltyRateOffset.ShouldBeEqualTo(model.PenaltyRateOffset);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_OldInterestMonthlyRate__should_populate_the_model()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.OldInterestMonthlyRate = 0.005m.ToString();

            var saved = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);
            saved.OldInterestMonthlyRate.ShouldBeEqualTo(model.OldInterestMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_NewInterestMonthlyRate__should_populate_the_model()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.NewInterestMonthlyRate = 0.005m.ToString();

            var saved = SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model);
            saved.NewInterestMonthlyRate.ShouldBeEqualTo(model.NewInterestMonthlyRate);
        }
    }
}