using System;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousBatchListPageWrapper
    {
        public SubcutaneousBatchEditPageWrapper AddNewBatch(string batchName = null)
        {
            if (batchName is null)
            {
                batchName = Guid.NewGuid().ToString().Substring(0, 29);
            }

            var request = new CreateBatchAngular.Request
            {
                Name = batchName
            };

            var saveResult = SubcutaneousBatchesControllerWrapper.Create(request);
            saveResult.Alert.IsSuccess().ShouldBeTrue(() => saveResult.Alert.Text);
            saveResult.Alert.Text.ShouldBeEqualTo(CreateBatchAngular.Message_BatchWasSuccessfullyCreated);
            var addedBatch = saveResult.Items.First(x => x.Name == batchName);
            var identifier = addedBatch.Id;

            var editableBatch = SubcutaneousBatchesControllerWrapper.Edit(identifier);
            return new SubcutaneousBatchEditPageWrapper(editableBatch);
        }

        public SubcutaneousBatchEditPageWrapper EditBatch(string destinationBatch)
        {
            var batchList = SubcutaneousBatchesControllerWrapper.List();
            var match = batchList.Items.First(x => x.Name == destinationBatch);
            var editableBatch = SubcutaneousBatchesControllerWrapper.Edit(match.Id);
            return new SubcutaneousBatchEditPageWrapper(editableBatch);
        }
    }
}