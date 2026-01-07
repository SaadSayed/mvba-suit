using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_except_Name__should_return_an_error()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            // ReSharper disable once AssignNullToNotNullAttribute
            model.Name = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_except_EffectiveTaxYear__should_return_an_error()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            // ReSharper disable once AssignNullToNotNullAttribute
            model.EffectiveTaxYear = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_rate_with_required_fields_except_InterestCalcType__should_return_an_error()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            // ReSharper disable once AssignNullToNotNullAttribute
            model.InterestCalcType = null;

            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CalculateFees()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.CalculateFees.ShouldBeFalse();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.CalculateFees.ShouldBeEqualTo(model.CalculateFees);

            createResult.CalculateFees = true;
            SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Update(createResult);
            getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.CalculateFees.ShouldBeEqualTo(createResult.CalculateFees);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);

            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_EffectiveTaxYear()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);

            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.EffectiveTaxYear.ShouldBeEqualTo(model.EffectiveTaxYear);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_InterestCalcType()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);

            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.InterestCalcType.Key.ShouldBeEqualTo(model.InterestCalcType.Key);
            getResult.InterestCalcType.Description.ShouldBeEqualTo(model.InterestCalcType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PenaltyMonthlyRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMonthlyRate = 0.01m.ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.PenaltyMonthlyRate.ShouldBeEqualTo(model.PenaltyMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PenaltyMaxRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyMaxRate = 0.12m.ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.PenaltyMaxRate.ShouldBeEqualTo(model.PenaltyMaxRate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PenaltyRateOffset()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.PenaltyRateOffset = 0.05m.ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.PenaltyRateOffset.ShouldBeEqualTo(model.PenaltyRateOffset);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_OldInterestMonthlyRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.OldInterestMonthlyRate = 0.005m.ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.OldInterestMonthlyRate.ShouldBeEqualTo(model.OldInterestMonthlyRate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_NewInterestMonthlyRate()
        {
            var model = new PenaltyAndInterestRateReactModel();
            Common.SetRequiredFields(model);
            model.NewInterestMonthlyRate = 0.005m.ToString();

            var createResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Create(model);
            var getResult = SubcutaneousPenaltyAndInterestRatesReactControllerWrapper.Get(createResult.Id);
            getResult.NewInterestMonthlyRate.ShouldBeEqualTo(model.NewInterestMonthlyRate);
        }
    }
}