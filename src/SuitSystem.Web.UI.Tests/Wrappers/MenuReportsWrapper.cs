using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class MenuReportsWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public MenuReportsWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public YearTotalsReportPageWrapper YearTotals()
		{
			this.UiState("go to Year Totals report page", x => x.LinkWithId("lnkYearTotalsReport").ClickAndWaitForAngular());
			return new YearTotalsReportPageWrapper(this);
		}
		
        public static class Controls
        {
            public static AngularNavigationControlWrapper YearTotals(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Year Totals"));
            }
        }
    }
}