using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Bankruptcy.Tract
{
    [TestFixture]
    public class BankruptcyTractFromBatchNewPageTests : BaseBrowserTestWithCanChangeBankruptciesPermission
    {
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test][Retry(2)]
        public void Should_be_able_to_add_a_new_Tract_by_picking_from_the_Batch_dropdown()
        {
            Start
                .OnHomePage().Menu().Batches()
                .AddNewBatch()
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
                .Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
                .WorkingSets()
                .Menu() // now we can click to 'Add' a new suit
                .SearchBankruptcies().AddNew()
                .FillPacerData()
                .SaveWithPacerData()
                .ReturnToBankruptcyCaseDetails()
                .NewTract()
                .CreateFromBatch()
                .Save();
        }
    }
}