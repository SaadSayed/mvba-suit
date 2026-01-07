using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using OpenQA.Selenium;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class CitationEditPageWrapper : SuitCaseRelatedPageBase
	{
		public CitationEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public SuitCaseDetailPageWrapper Delete()
		{
			this.UiState(
				x => x.NavigationControlWithId("btnDelete").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.DivWithId("deleteModal_btnDelete").IsVisible().IsTrue),
				x => x.DivWithId("deleteModal_btnDelete").Element.FindElement(By.Id("deleteModal_btnDelete_btnConfirm")).ClickAndWaitForAngular(x), // are you sure
				x => x.WaitUntil(y => string.IsNullOrEmpty(y.Page().Title()) == false))
				;
			this.UiState(
				x => x.WaitUntil(y => y.Page().Title().Contains("Case")),
				x => x.is_on_Detail_page<Case>()
			);
			return new SuitCaseDetailPageWrapper(this);
		}

		public static class Controls
		{
			public static SpanWrapper DefendantName(IBrowserContext x)
			{
				return x.SpanWithId("defendantName");
			}
		}
	}
}