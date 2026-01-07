using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class FirmAttorneyNewPageWrapper : DoPageWrapper<FirmAttorneyNewPageWrapper.PageDoActionWrapper, FirmAttorneyNewPageWrapper>
	{
		public FirmAttorneyNewPageWrapper(IPageWrapper pageWrapper) : base(pageWrapper.BrowserContext)
		{
        }

        public FirmAttorneyEditPageWrapper Save()
        {
            Do(
                x => x.SaveButton.Click()
            );
            Do(
                x => x.should_not_get_field_is_required_error_message(x.Name)
            );
            Do(
                x => x.WaitUntil(y => FirmAttorneyEditPageWrapper.Controls.BarNumber(y).IsVisible().IsTrue),
                x => x.WaitUntil(y => FirmAttorneyEditPageWrapper.Controls.BarNumber(y).Text() != "", "BarNumber:" + FirmAttorneyEditPageWrapper.Controls.Name(x.BrowserContext).Text())
            );
            return new FirmAttorneyEditPageWrapper(this);
        }

        public FirmAttorneyNewPageWrapper FillMinimalFields(string name = "Bob", string barNumber = "1231231")
        {
            Do(
                x => x.Name.SetTo(name),
                x => x.BarNumber.SetTo(barNumber)
            );
            return this;
        }

        public class PageDoActionWrapper : DoActionWrapperBase
		{
			public TextBoxAndLabelWrapper Name => Controls.Name(BrowserContext);
			public TextBoxAndLabelWrapper BarNumber => Controls.BarNumber(BrowserContext);
			public DropDownListAndLabelWrapper Firm => Controls.Firm(BrowserContext);
			public DropDownListAndLabelWrapper FirmLocation => Controls.FirmLocation(BrowserContext);
			public ReactNavigationControlWrapper SaveButton => Controls.SaveButton(BrowserContext);
		}

		public static class Controls
		{
			public static TextBoxAndLabelWrapper Name(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Name:");
			}
			public static TextBoxAndLabelWrapper BarNumber(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Bar Number:");
			}
			public static DropDownListAndLabelWrapper Firm(IBrowserContext x)
			{
				return new DropDownListAndLabelWrapper(x, "Firm:");
			}
			public static DropDownListAndLabelWrapper FirmLocation(IBrowserContext x)
			{
				return new DropDownListAndLabelWrapper(x, "Firm Location:");
			}
			public static ReactNavigationControlWrapper SaveButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithText("Save"), NavigationControlIconType.Save);
			}
		}
	}
}