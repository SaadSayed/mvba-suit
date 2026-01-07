using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class JurisdictionListPageWrapper : IPageWrapper
	{
		public JurisdictionListPageWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }

		public JurisdictionEditPageWrapper SelectJurisdiction(string jurisdictionName)
		{
			this.UiState(
				x => x.LinkWithText(jurisdictionName).ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide()
			);
			return new JurisdictionEditPageWrapper(this);
		}
	}
}