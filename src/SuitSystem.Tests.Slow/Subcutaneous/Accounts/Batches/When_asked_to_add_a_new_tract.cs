using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Controllers.BatchControllerTests;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages;

namespace SuitSystem.Tests.Slow.Subcutaneous.Accounts.Batches
{
    [TestFixture]
    public class When_asked_to_add_a_new_tract : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test][Retry(2)]
        public void Should_be_able_to_add_a_new_Tract_by_picking_from_the_Batch_dropdown()
        {
            TestObjects.GetOrCreateCounty("Bosque");

            Start
                .OnHomePage().Menu()
                .Accounts().MyBatches()
                .AddNewBatch()
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
                .Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
                .Case()
                .CreateCase()
                .AddSuit_click_Create_Case()
                .FillMinimalFieldsWithCounty("Bosque").Save()
                .ReturnToCaseDetail()
                .NewTract()
                .CreateFromBatch()
                .Save()
                ;
        }
    }
}
