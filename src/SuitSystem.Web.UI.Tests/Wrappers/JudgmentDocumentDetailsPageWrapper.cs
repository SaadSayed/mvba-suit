using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class JudgmentDocumentDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public JudgmentDocumentDetailsPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public DocumentGenerationResultsPageWrapper Generate(string title, string expectedResult = "Success")
		{
			new GenerateDocumentProcessWrapper(this).Generate(expectedResult, title);
			return new DocumentGenerationResultsPageWrapper(this, _suitCaseDetailPageWrapper);
		}
	}
}