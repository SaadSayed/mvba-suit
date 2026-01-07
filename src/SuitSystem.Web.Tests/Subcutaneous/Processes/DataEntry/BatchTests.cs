using System.Diagnostics;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Messaging.Enterprise.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
    [UsedImplicitly]
    public class BatchTests
    {
        [TestFixture]
        public class CreateBatchAngularTest : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            protected override void After_Last_Test()
            {
                ClearRavenDb();
                base.After_Last_Test();
            }

            [Test][Retry(2)]
            public void Given_a_batch_with_spaces__it_should_display_an_error_message()
            {
                SubcutaneousBatchesControllerWrapper.Create(new CreateBatchAngular.Request
                {
                    Name = ""
                }, "Name is required.", false);
            }
        }

        [TestFixture]
        public class CreateCaseFromBatchTest : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            protected override void After_Last_Test()
            {
                ClearRavenDb();
                base.After_Last_Test();
            }

            [Test][Retry(2)]
            [Ignore("crosstalk")]
            public void Given_a_Batch___When_asked_to_create_a_Case___it_should_create_a_case()
            {
                var batchWrapper = TestObjects.NewBatch("W1234")
                    .AddBatchEnterprisePropertyAccount("A1234");

                batchWrapper
                    .GotoBatchDetails()
                    .SelectBatchPropertyAccount("A1234", batchWrapper)
                    .CreateCase();

                var cases = Repository.GetAll<Case>().ToList();
                cases.Count.ShouldBeEqualTo(1, "case not created");

                var files = Wrappers.Subcutaneous.FileSystem.FileSystem;
                files.Count.ShouldBeEqualTo(2);
                var dataFileName = Wrappers.Subcutaneous.FileSystem.GetFiles("Enterprise.Messages", @"\.data$").Single();
                var content = Wrappers.Subcutaneous.FileSystem.ReadAllText(dataFileName);
                var lastAction = JsonReaderWriter.DeserializeFromJsonString<LastAction>(content);
                lastAction.Event.StartsWith(SuitCaseEventType.CaseCreated.Description).ShouldBeTrue();
            }

            [Test][Retry(2)]
            public void Given_a_Batch___When_asked_to_create_a_Case_without_selecting_a_property_account___it_should_not_create_a_case()
            {
                TestObjects.NewBatch("W12345897")
                    .AddBatchEnterprisePropertyAccount("A12345")
                    .GotoBatchDetails()
                    .CreateCase(ContinueToCreateCaseFromBatchAngular.SelectAtLeastOnePropertyAccount, false);
            }
        }

        [TestFixture]
        public class DeleteBatchPropertyAccountTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Given_1_BatchPropertyAccount_associated_with_1_Batch___When_the_BatchPropertyAccount_is_deleted___it_should_delete_the_BatchPropertyAccount()
            {
                var batchWrapper = TestObjects.NewBatch("W12345897")
                    .AddBatchEnterprisePropertyAccount("A1235674");

                var deletedEnterprisePropertyAccountIds = batchWrapper
                    .GotoBatchDetails()
                    .SelectBatchPropertyAccount("A1235674", batchWrapper)
                    .DeleteMultipleBatchPropertyAccounts();

                var batch = RavenDbRepository.Get<RavenBatch>(batchWrapper.Batch.Id);
                Debug.Assert(batch != null, nameof(batch) + " != null");
                batch.PropertyAccounts.Where(x => x.EnterprisePropertyAccountId.In(deletedEnterprisePropertyAccountIds)).ToList().Count.ShouldBeEqualTo(0, "failed to delete the PropertyAccount");
            }

            [Test][Retry(2)]
            public void Given_2_BatchPropertyAccounts_associated_with_1_Batch___When_no_BatchPropertyAccount_is_selected_to_delete___it_should_show_an_appropriate_failure_message()
            {
                TestObjects.NewBatch("W1234")
                    .AddBatchEnterprisePropertyAccount("A1234")
                    .AddBatchEnterprisePropertyAccount("B2345")
                    .GotoBatchDetails()
                    .DeleteMultipleBatchPropertyAccounts(ContinueToCreateCaseFromBatchAngular.SelectAtLeastOnePropertyAccount, false, 422);
            }
        }

        [TestFixture]
        public class DeleteMultipleBatchesAngularTest : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
        {
            [Test][Retry(2)]
            public void Given_a_Batch_with_1_PropertyAccount___When_the_Batch_is_deleted___it_should_delete_the_BatchPropertyAccount()
            {
                BatchModel batchModel = null;
                TestObjects.NewBatch("W1234")
                    .GetModel(m => batchModel = m)
                    .AddBatchEnterprisePropertyAccount("A1234")
                    .GotoBatchList()
                    .AddBatchToDeleteList(batchModel.Id)
                    .DeleteMultipleBatches();

                var ravenBatch = RavenDbRepository.Get<RavenBatch>(batchModel.Id);
                ravenBatch.ShouldBeNull();
            }
        }
    }
}