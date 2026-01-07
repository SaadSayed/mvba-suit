using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class FirmsListPageWrapper : DoPageWrapper<FirmsListPageWrapper.PageDoActionWrapper, FirmsListPageWrapper>
	{
		public FirmsListPageWrapper(IPageWrapper pageWrapper) : base(pageWrapper.BrowserContext)
		{
        }

        public FirmNewPageWrapper New()
        {
            Do(
                    x => x.NewButton.Click(),
                    x => x.BrowserContext.WaitForSpinnerToHide(),
                    x => x.WaitUntil(y => FirmNewPageWrapper.Controls.SaveButton(y).IsVisible().IsTrue)
                )
                .UiState(
                    x => FirmEditPageWrapper.Controls.NewButton(x).ShouldNotBeVisible(),
                    x => FirmEditPageWrapper.Controls.Name(x).ShouldBeVisible(),
                    x => FirmEditPageWrapper.Controls.AddLocationButton(x).ShouldNotBeVisible()
                );
            return new FirmNewPageWrapper(this);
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