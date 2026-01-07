using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class TeaReportPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public TeaReportPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public TeaReportEditPageWrapper Edit(string county, string district, string year)
        {

            this.UiState(
                x => Controls.Counties(x).Select(county),
                x => Controls.SchoolDistricts(x).Select(district),
                x => Controls.Year(x).SetTo(year),
                x => Controls.Edit(x).Click(),
                x => x.WaitForSpinnerToHide()
            );

            return new TeaReportEditPageWrapper(this);
        }

        public static class Controls
        {
            public static AngularMultiSelectWrapper Counties(IBrowserContext x)
            {
                return x.MultiSelectWithLabel("Counties:");
            }

            public static AngularMultiSelectWrapper SchoolDistricts(IBrowserContext x)
            {
                return x.MultiSelectWithLabel("School Districts:");
            }

            public static IAmGenericInputThatCanBeChanged Year(IBrowserContext x)
            {
                return x.Set("Year:");
            }

            public static AngularNavigationControlWrapper Edit(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Edit"));
            }
            public static AngularNavigationControlWrapper SummaryReport(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Summary Report"));
            }
            public static AngularNavigationControlWrapper ListErrors(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("List Errors"));
            }
            public static AngularNavigationControlWrapper LevyCollectionReport(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Levy Collection Report"));
            }
            public static AngularNavigationControlWrapper DelinquentCollectionReport(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Delinquent Collection Report"));
            }
            public static AngularNavigationControlWrapper FirstYearCollectionReport(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("First Year Collection Report"));
            }
        }
    }
}