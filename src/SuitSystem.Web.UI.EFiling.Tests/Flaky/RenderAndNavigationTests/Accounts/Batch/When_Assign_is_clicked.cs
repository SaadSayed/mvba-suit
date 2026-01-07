using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Accounts.Batch
{
    [TestFixture]
    public class When_Assign_is_clicked : BrowserTestBase
    {
        [Test][Retry(2)]
        public void Should_show_populated_Assign_To_ddl_in_the_popup()
        {
            Start
                .OnHomePage()
                .Menu()
                .Batches()
                .AddNewBatch()
                .UiState(
                    x => BatchEditPageWrapper.Controls.AssignButton(x).Click(),
                    x => x.WaitUntil(y => BatchEditPageWrapper.Controls.AssignPopup.AssignTo(x).IsVisible().IsTrue),
                    x => BatchEditPageWrapper.Controls.AssignPopup.AssignTo(x).HasOption("Aeridy Williams").ShouldBeTrue()
                );
        }
    }
}
