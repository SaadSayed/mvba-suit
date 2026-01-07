using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class LegalDocumentListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public LegalDocumentListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public LegalDocumentNewPageWrapper AddNew()
		{
			this.UiState(x => x.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular());
			return new LegalDocumentNewPageWrapper(this);
		}

        public LegalDocumentEditPageWrapper Edit(string legalDocumentName)
		{
            this.UiState(x => x.LinkWithId("legalDocument_" + legalDocumentName.Replace(" ", "")).ClickAndWaitForAngular());
            return new LegalDocumentEditPageWrapper(this);
		}
	}
}