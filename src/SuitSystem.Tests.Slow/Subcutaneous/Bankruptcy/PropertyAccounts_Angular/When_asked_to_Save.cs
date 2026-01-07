using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_Angular
{
    [TestFixture]
    public class When_asked_to_Save : SubcutaneousIntegrationTestBase
    {
        private BankruptcyTract _bankruptcyTract;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _bankruptcyTract = Common.CreateCaseAndTract();
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());

            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_Jurisdiction__should_return_an_error_alert()
        {
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);

            model.Jurisdiction = null;

            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);

            model.AccountNumber = null;

            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_all_required_fields__should_return_a_success_alert()
        {
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);

            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model); // implicit
        }

    }
}