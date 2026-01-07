using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.PenaltyAndInterestRates_Angular
{
    [TestFixture]
    public class When_asked_to_Save_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.PenaltyAndInterestRatesController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Name = null;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_InterestCalcType__should_return_an_error_alert()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.InterestCalcType.SelectedValue = null;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EffectiveTaxYear__should_return_an_error_alert()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.EffectiveTaxYear = 0;

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = SubcutaneousPenaltyAndInterestRatesControllerWrapper.New();
            Common.SetRequiredFields(model);

            model.Name = new string('x', PenaltyAndInterestRateMap.NameMaxLength + 1);

            SubcutaneousPenaltyAndInterestRatesControllerWrapper.Save(model, expectSuccess: false);
        }
    }
}