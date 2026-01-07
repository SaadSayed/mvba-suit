using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_Angular
{
    [TestFixture]
    public class When_asked_to_Delete : SubcutaneousIntegrationTestBase
    {
        private BankruptcyTract _bankruptcyTract;

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            _bankruptcyTract = Common.CreateCaseAndTract();
            var model = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(_bankruptcyTract.Id.ToString());
            Common.SetRequiredFields(model, _bankruptcyTract);

            var saveResult = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var deleteResult = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Delete(model.Id);
            deleteResult.IsSuccess().ShouldBeTrue(() => deleteResult.Text);
        }
    }
}