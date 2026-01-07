using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class HomePageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public HomePageWrapper(IBrowserContext browserContext)
		{
			_browserContext = browserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public WorkingSetListWrapper MyWorkingSets()
		{
			this.UiState(x => x.LinkWithText("My Working Sets").ClickAndWaitForAngular());
			return new WorkingSetListWrapper(this);
		}

		public StatisticsPageWrapper Statistics()
		{
			this.UiState(x => x.LinkWithText("Statistics").ClickAndWaitForAngular());
			this.UiState(x => x.RefreshPage());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new StatisticsPageWrapper(this);
		}

		public CaseSearchPageWrapper Suits()
		{
			this.UiState(x => x.LinkWithText("Suits").ClickAndWaitForAngular());
			return new CaseSearchPageWrapper(this);
		}

		public TeaReportPageWrapper TeaReports()
		{
			this.UiState(x => x.NavigationControlWithText("Texas Education Agency (TEA) Reports").ClickAndWaitForAngular());
			return new TeaReportPageWrapper(this);
		}
	}
}