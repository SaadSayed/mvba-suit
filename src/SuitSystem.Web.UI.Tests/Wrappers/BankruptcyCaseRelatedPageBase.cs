using FluentBrowserAutomation;

using FluentWebControls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public abstract class BankruptcyCaseRelatedPageBase : IPageWrapper
	{
		protected readonly BankruptcyCaseDetailsPageWrapper CaseDetailsPageWrapper;
		private readonly IBrowserContext _browserContext;

		protected BankruptcyCaseRelatedPageBase(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
		{
			CaseDetailsPageWrapper = caseDetailsPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		protected static string GetLinkId(LinkData linkData)
		{
			return $"lnk{((ILinkData)linkData).Id}"; //.Href.Replace('/', '_').TrimStart('_');
		}

		public BankruptcyCaseDetailsPageWrapper ReturnToBankruptcyCase()
		{
			const string buttonText = " Bankruptcy Case";
			this.UiState("click: "+buttonText,
				x => x.NavigationControlWithId("lnkBankruptcyCase").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return CaseDetailsPageWrapper;
		}

		public BankruptcyTractEditPageWrapper ReturnToTractPage()
		{
			const string buttonText = " Bankruptcy Tract";
			this.UiState("click: "+buttonText,
				x => x.NavigationControlWithId("lnkBankruptcyTract").ClickAndWaitForAngular());
			return new BankruptcyTractEditPageWrapper(CaseDetailsPageWrapper, CaseDetailsPageWrapper);
		}
	}
}