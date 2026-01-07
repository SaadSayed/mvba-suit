using System.Linq;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Accounts.Batch
{
    [TestFixture]
    public class Retain_search_terms : BrowserTestBase
    {
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test]
        [Retry(2)]
        public void When_you_add_property_accounts__should_not_retain_search_term_values()
        {
            const string county = "Bosque County";
            Start
                .OnHomePage()
                .Menu()
                .Batches()
                .AddNewBatch()
                .AddFromEnterpriseSearch()
                .AddPropertyAccountToBatch(county, AddToBatchAngular.AccountsWereAddedToYourBatchMessage, "John", count: 3)
                .UiState(x =>
                {
                    x.WaitUntil(y =>
                    {
                        var listItems = BatchEditPageWrapper.Controls.AccountList(x).Rows().ToList();
                        return listItems.Count == 3;
                    });
                })
                .AddFromEnterpriseSearch()
                .UiState(
                    x =>
                    {
                        x.InputWithLabel("Jurisdiction:").Text().ShouldBeEqualTo(county);
                        x.InputWithId("searchName").Text().ShouldBeEqualTo("");
                        x.ButtonsWithClassName("cancelAddAccounts").First().ClickAndWaitForAngular();
                    }
                );
        }
    }

}
