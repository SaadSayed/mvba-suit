using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.EFiling.Tests.Wrappers.Extensions
{
	public static class CaseDetailPageWrapperExtensions
	{
		public static EFileTexasCaseFilingEnvelopePageWrapper EFile(this SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			suitCaseDetailPageWrapper.UiState(x => SuitCaseDetailPageWrapper.Controls.EFile(x).Click());
			suitCaseDetailPageWrapper.UiState(x => x.WaitUntil(y => y.NavigationControlWithText("Case").IsVisible().IsTrue, errorMessage:"wait for Case Filings page to render"));
			return new EFileTexasCaseFilingEnvelopePageWrapper(suitCaseDetailPageWrapper);
		}
	}
}