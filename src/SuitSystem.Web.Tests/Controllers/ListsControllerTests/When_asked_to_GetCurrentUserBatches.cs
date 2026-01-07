using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Controllers.ListsControllerTests
{
    [TestFixture]
    public class When_asked_to_GetCurrentUserBatches : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            ClearRavenDb();

            base.Before_Each_Test();
        }

        [Test][Retry(2)]
        public void Given_the_user_has_batches__should_return_the_BatchId_as_the_Id_for_each_batch()
        {
            var batchModel = SubcutaneousBatchesControllerWrapper.New();
            batchModel.Name = "Test";
            batchModel.IsDefault = true;
            var batchSaveResult = SubcutaneousBatchesControllerWrapper.Save(batchModel);
            batchSaveResult.Alert.IsSuccess().ShouldBeTrue(() => batchSaveResult.Alert.Text);
            batchSaveResult.Id.IndexOf('/').ShouldBeEqualTo(-1);  // if has / it is the Id field not the BatchId field

            var model = SubcutaneousListsControllerWrapper.GetCurrentUserBatches();
            model.Values.Count.ShouldBeEqualTo(1);
            var batch = model.Values.First();
            batch.Identifier.ShouldBeEqualTo(batchSaveResult.Id);
        }

        [Test][Retry(2)]
        public void Given_the_user_has_batches__should_return_the_batch_Name_as_the_DisplayText_for_each_batch()
        {
            var batchModel = SubcutaneousBatchesControllerWrapper.New();
            batchModel.Name = Guid.NewGuid().ToString().Substring(0, RavenBatch.MaxNameLength);
            batchModel.IsDefault = true;
            var batchSaveResult = SubcutaneousBatchesControllerWrapper.Save(batchModel);
            batchSaveResult.Alert.IsSuccess().ShouldBeTrue(() => batchSaveResult.Alert.Text);
            batchSaveResult.Id.IndexOf('/').ShouldBeEqualTo(-1);  // if has / it is the Id field not the BatchId field

            var model = SubcutaneousListsControllerWrapper.GetCurrentUserBatches();
            model.Values.Count.ShouldBeEqualTo(1);
            var batch = model.Values.First();
            batch.DisplayText.ShouldBeEqualTo(batchModel.Name);
        }

        [Test][Retry(2)]
        public void Given_the_user_has_batches__should_return_the_batches_ordered_by_descending_dateCreated()
        {
            var batchModel1 = SubcutaneousBatchesControllerWrapper.New();
            batchModel1.Name = "A";
            var batchSaveResult1 = SubcutaneousBatchesControllerWrapper.Save(batchModel1);
            batchSaveResult1.Alert.IsSuccess().ShouldBeTrue(() => batchSaveResult1.Alert.Text);
            batchSaveResult1.Id.IndexOf('/').ShouldBeEqualTo(-1);  // if has / it is the Id field not the BatchId field

            // ----------- update the DateCreated so it will be much older than the next one we create
            var mediator = IoCUtility.GetInstance<IMediator>();
            var batch1 = mediator.Send(new TryGetBatchByKey.Request(batchSaveResult1.Id)).Result;
            // ReSharper disable once PossibleInvalidOperationException
            batch1.DateCreated = batch1.DateCreated.Value.AddYears(-1);
            mediator.Send(new SaveBatchInRavenDb.Request(batch1)).Wait();

            var batchModel2 = SubcutaneousBatchesControllerWrapper.New();
            batchModel2.Name = "Z";
            var batchSaveResult2 = SubcutaneousBatchesControllerWrapper.Save(batchModel2);
            batchSaveResult2.Alert.IsSuccess().ShouldBeTrue(() => batchSaveResult2.Alert.Text);
            batchSaveResult2.Id.IndexOf('/').ShouldBeEqualTo(-1);  // if has / it is the Id field not the BatchId field

            var currentUserBatches = SubcutaneousListsControllerWrapper.GetCurrentUserBatches();
            currentUserBatches.Values.Count.ShouldBeEqualTo(2);
            var first = currentUserBatches.Values.First();
            first.DisplayText.ShouldBeEqualTo(batchModel2.Name); // was created last
            var last = currentUserBatches.Values.Last();
            last.DisplayText.ShouldBeEqualTo(batchModel1.Name); // was created first
        }
    }
}