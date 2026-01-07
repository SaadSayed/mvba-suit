using FluentBrowserAutomation;

using JetBrains.Annotations;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SubjurisdictionEditPageWrapper : IPageWrapper
	{
		public SubjurisdictionEditPageWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }

		public SubjurisdictionEditPageWrapper Save(string errorMessage = null)
		{
			this.UiState(x => x.ButtonWithText("Save").ClickAndWaitForAngular());
			if (errorMessage is null)
			{
				this.UiState(
					x => x.WaitForSpinnerToHide(),
					x => x.get_success_message_angular("Subjurisdiction has been saved")
				);
			}
			else
			{
				this.UiState(x => x.get_angular_error_message(errorMessage));
			}
			return this;
		}

		public SubjurisdictionEditPageWrapper SetDisplayOrderNumberTo(int i)
		{
			this.UiState(
				x => Controls.DisplayOrderNumber(x).SetTo(i.ToString()),
				x => Controls.DisplayOrderNumber(x).Text().ShouldBeEqualTo(i.ToString())
			);
			return this;
		}

		public static class Controls
		{
			[Pure]
			public static TextBoxAndLabelWrapper DisplayOrderNumber(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Display Order Number:");
			}
			[Pure]
			public static AngularNavigationControlWrapper SaveButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithText("Save"));
			}
		}
	}
}