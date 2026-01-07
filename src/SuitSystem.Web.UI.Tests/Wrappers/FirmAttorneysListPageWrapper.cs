using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class FirmAttorneysListPageWrapper : DoPageWrapper<FirmAttorneysListPageWrapper.PageDoActionWrapper, FirmAttorneysListPageWrapper>
	{
		public FirmAttorneysListPageWrapper(IPageWrapper pageWrapper) : base(pageWrapper.BrowserContext)
		{
        }

        public FirmAttorneyNewPageWrapper New()
        {
            Do(
                    x => x.NewButton.Click(),
                    x => x.BrowserContext.WaitForSpinnerToHide(),
                    x => x.WaitUntil(y => FirmAttorneyNewPageWrapper.Controls.SaveButton(y).IsVisible().IsTrue),
                    x => x.WaitUntil(y => FirmAttorneyNewPageWrapper.Controls.BarNumber(y).IsVisible().IsTrue)
                )
                .UiState(
                    x => FirmAttorneyEditPageWrapper.Controls.NewButton(x).ShouldNotBeVisible()
                );
            return new FirmAttorneyNewPageWrapper(this);
        }

        public class PageDoActionWrapper : DoActionWrapperBase
		{
			public ReactNavigationControlWrapper NewButton => Controls.NewButton(BrowserContext);
			public TextBoxWrapper SearchBox => Controls.SearchBox(BrowserContext);
			public DivWrapper NoItemsDiv => Controls.NoItemsDiv(BrowserContext);
		}

		public static class Controls
		{
			public static ReactNavigationControlWrapper NewButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithText("New"), NavigationControlIconType.New);
			}
			public static TextBoxWrapper SearchBox(IBrowserContext x)
			{
				return x.TextBoxWithId("listSearch");
			}
			public static DivWrapper NoItemsDiv(IBrowserContext x)
			{
				return x.DivWithId("divNoItems");
			}
		}
	}
}