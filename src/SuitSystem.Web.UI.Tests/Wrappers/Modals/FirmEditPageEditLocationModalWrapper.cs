using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class FirmEditPageEditLocationModalWrapper : DoPageWrapper<FirmEditPageEditLocationModalWrapper.PageDoActionWrapper, FirmEditPageEditLocationModalWrapper>
	{
		public FirmEditPageEditLocationModalWrapper(IPageWrapper pageWrapper)
			: base(pageWrapper.BrowserContext)
		{
		}

		public FirmEditPageWrapper Save()
		{
			Do(
				x=>x.SaveButton.Click()
			);
			return new FirmEditPageWrapper(this);
		}

		public class PageDoActionWrapper : DoActionWrapperBase
		{
			public TextBoxAndLabelWrapper LocationName => Controls.LocationName(BrowserContext);
			public AngularAddressFieldWrapper Address => Controls.Address(BrowserContext);
			public PhoneNumberAndExtnFieldWrapper Phone => Controls.Phone(BrowserContext);
			public PhoneNumberAndExtnFieldWrapper Fax => Controls.Fax(BrowserContext);
			public ReactNavigationControlWrapper CancelButton => Controls.CancelButton(BrowserContext);
			public ReactNavigationControlWrapper SaveButton => Controls.SaveButton(BrowserContext);
		}

		public static class Controls
		{
			public static TextBoxAndLabelWrapper LocationName(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Location Name:");
			}

			public static AngularAddressFieldWrapper Address(IBrowserContext x)
			{
				return new AngularAddressFieldWrapper("Address", x);
			}

			public static PhoneNumberAndExtnFieldWrapper Phone(IBrowserContext x)
			{
				return new PhoneNumberAndExtnFieldWrapper(x, "phone");
			}

			public static PhoneNumberAndExtnFieldWrapper Fax(IBrowserContext x)
			{
				return new PhoneNumberAndExtnFieldWrapper(x, "fax");
			}

			public static ReactNavigationControlWrapper CancelButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithText("cancelBtn_locationModal"), NavigationControlIconType.Cancel);
			}
			public static ReactNavigationControlWrapper SaveButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithId("saveBtn_locationModal"), NavigationControlIconType.Save);
			}
		}
	}
}