using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class DismissalsAndReleasesDocumentDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public DismissalsAndReleasesDocumentDetailsPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public DocumentGenerationResultsPageWrapper Generate(string expectedResult = "Success")
		{
			new GenerateDocumentProcessWrapper(this).Generate(expectedResult);
			return new DocumentGenerationResultsPageWrapper(this, _suitCaseDetailPageWrapper);
		}
	}
}