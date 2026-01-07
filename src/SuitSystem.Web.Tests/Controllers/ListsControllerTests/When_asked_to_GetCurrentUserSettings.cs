using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.ListsControllerTests
{
    [TestFixture]
    public class When_asked_to_GetCurrentUserSettings : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_the_user_has_a_default_batch__should_return_the_BatchId_as_the_Id_of_the_batch()
        {
            var batchModel = SubcutaneousBatchesControllerWrapper.New();
            batchModel.Name = "Test";
            batchModel.IsDefault = true;
            var batchSaveResult = SubcutaneousBatchesControllerWrapper.Save(batchModel);
            batchSaveResult.Alert.IsSuccess().ShouldBeTrue(() => batchSaveResult.Alert.Text);
            batchSaveResult.Id.IndexOf('/').ShouldBeEqualTo(-1);  // if has / it is the Id field not the BatchId field

            batchModel = SubcutaneousBatchesControllerWrapper.Edit(batchSaveResult.Id);
            batchModel.Id.IndexOf('/').ShouldBeEqualTo(-1);  // if has / it is the Id field not the BatchId field

            var model = SubcutaneousListsControllerWrapper.GetCurrentUserSettings();
            model.DefaultBatch.Key.ShouldBeEqualTo(batchModel.Id);
            model.DefaultBatch.Description.ShouldBeEqualTo(batchModel.Name);
        }
    }
}