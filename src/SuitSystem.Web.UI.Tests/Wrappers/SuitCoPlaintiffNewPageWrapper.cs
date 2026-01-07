using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitCoPlaintiffNewPageWrapper : SuitCaseRelatedPageBase
	{
		public SuitCoPlaintiffNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public SuitCoPlaintiffNewPageWrapper Save()
		{
			this.UiState(x => x.NavigationControlWithText("Save").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public void get_error_message(string message)
		{
			this.UiState(x => x.get_error_message_angular(message));
		}
	}
}