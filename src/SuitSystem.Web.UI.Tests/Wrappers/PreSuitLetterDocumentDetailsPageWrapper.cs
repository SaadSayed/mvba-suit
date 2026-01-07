using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class PreSuitLetterDocumentDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public PreSuitLetterDocumentDetailsPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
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

        public class Controls
        {
            public static AngularNavigationControlWrapper Generate(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Generate"));
            }
        }
	}
}