using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Controllers.BatchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.Batches
{
    [TestFixture]
    public class When_asked_to_add_accounts_in_a_batch_to_another_batch : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test][Retry(2)]
        public void Given_one_other_batch__should_add_the_accounts_to_that_batch()
        {
            const string destinationBatch = "Destination Batch";
            const string sourceBatch = "Source Batch";
            const string countyName = "Bosque County";

            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .MyBatches()
                .AddNewBatch(destinationBatch)
                .ReturnToBatches()
                .AddNewBatch(sourceBatch)
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch(countyName, AddToBatchAngular.AccountsWereAddedToYourBatchMessage, "John", count: 2)
                .ReturnToBatches()
                .EditBatch(destinationBatch);
        }
    }
}