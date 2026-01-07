using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class FirmNewPageWrapper : DoPageWrapper<FirmNewPageWrapper.PageDoActionWrapper, FirmNewPageWrapper>
	{
		public FirmNewPageWrapper(IPageWrapper pageWrapper) : base(pageWrapper.BrowserContext)
		{
        }

        public FirmEditPageWrapper Save()
        {
            Do(
                x => x.SaveButton.Click()
            );
            Do(
                x => x.should_not_get_field_is_required_error_message(x.Name)
            );
            Do(
                x => x.WaitUntil(y => FirmEditPageWrapper.Controls.Name(y).IsVisible().IsTrue),
                x => x.WaitUntil(y => FirmEditPageWrapper.Controls.AddLocationButton(y).IsVisible().IsTrue)
            );
            return new FirmEditPageWrapper(this);
        }

        public FirmNewPageWrapper FillMinimalFields(string name = "Before")
        {
            Do(
                x => x.Name.SetTo(name)
            );
            return this;
        }

        public class PageDoActionWrapper : DoActionWrapperBase
		{
			public TextBoxAndLabelWrapper Name => Controls.Name(BrowserContext);
			public ReactNavigationControlWrapper SaveButton => Controls.SaveButton(BrowserContext);
			public ReactNavigationControlWrapper AddLocationButton => Controls.AddLocationButton(BrowserContext);
		}

		public static class Controls
		{
			public static TextBoxAndLabelWrapper Name(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Name:");
			}
			public static ReactNavigationControlWrapper AddLocationButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithText("Add Location"), NavigationControlIconType.New);
			}
			public static ReactNavigationControlWrapper SaveButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithText("Save"), NavigationControlIconType.Save);
			}
		}
	}
}