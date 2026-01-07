using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.BatchControllerTests
{
    [TestFixture]
    public class When_asked_to_Create : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousBatchesControllerWrapper.Create(model);
            saveResult.Alert.IsSuccess().ShouldBeTrue(() => saveResult.Alert.Text);
        }

        [Test][Retry(2)]
        public void Given_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            model.Name = " ";

            SubcutaneousBatchesControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            model.Name = "";

            SubcutaneousBatchesControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test]
        [Retry(2)]
        public void Given_batch_with_name_already_exists__should_return_an_error_alert()
        {
            var model = new CreateBatchAngular.Request();
            Common.SetRequiredFields(model);

            model.Name = "test";

            SubcutaneousBatchesControllerWrapper.Create(model, expectSuccess: true);
            SubcutaneousBatchesControllerWrapper.Create(model, expectedMessage: "There is already batch with name test excluding special characters. Please choose another name for your batch.", expectSuccess: false);
        }
    }
}
