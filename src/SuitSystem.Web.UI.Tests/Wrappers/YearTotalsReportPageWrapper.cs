using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class YearTotalsReportPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public YearTotalsReportPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public YearTotalsReportPageWrapper Generate()
		{
			this.UiState(x => Controls.Download(x).Click());
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper Download(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Download"));
            }
        }
	}
}