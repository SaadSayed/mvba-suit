using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class FirmAttorneyEditPageWrapper : DoPageWrapper<FirmAttorneyEditPageWrapper.PageDoActionWrapper, FirmAttorneyEditPageWrapper>
	{
		public FirmAttorneyEditPageWrapper(IPageWrapper pageWrapper)
			: base(pageWrapper.BrowserContext)
		{
		}

		public class PageDoActionWrapper : DoActionWrapperBase
		{
			public TextBoxAndLabelWrapper Name => Controls.Name(BrowserContext);
			public SpanWrapper BarNumber => Controls.BarNumber(BrowserContext);

			public DropDownListAndLabelWrapper Firm => Controls.Firm(BrowserContext);
			public DropDownListAndLabelWrapper FirmLocation => Controls.FirmLocation(BrowserContext);
			public ReactNavigationControlWrapper NewButton => Controls.NewButton(BrowserContext);
			public ReactNavigationControlWrapper SaveButton => Controls.SaveButton(BrowserContext);
		}

		public static class Controls
		{
			public static TextBoxAndLabelWrapper Name(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "Name:");
			}
			public static SpanWrapper BarNumber(IBrowserContext x)
			{
				return x.SpanWithId("barNumber");
			}
			public static DropDownListAndLabelWrapper Firm(IBrowserContext x)
			{
				return new DropDownListAndLabelWrapper(x, "Firm:");
			}
			public static DropDownListAndLabelWrapper FirmLocation(IBrowserContext x)
			{
				return new DropDownListAndLabelWrapper(x, "Firm Location:");
			}
			public static ReactNavigationControlWrapper NewButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithText("New"), NavigationControlIconType.New);
			}
			public static ReactNavigationControlWrapper SaveButton(IBrowserContext x)
			{
				return new ReactNavigationControlWrapper(x.ButtonWithText("Save"), NavigationControlIconType.Save);
			}

			public static class List
			{

				public static ReactNavigationControlWrapper EditRowButton(IBrowserContext x, int zeroBasedIndex)
				{
					return new ReactNavigationControlWrapper(x.ButtonWithId("btnEditLocation_"+zeroBasedIndex), NavigationControlIconType.Edit);
				}
				public static ReactNavigationControlWrapper DeleteRowButton(IBrowserContext x, int zeroBasedIndex)
				{
					return new ReactNavigationControlWrapper(x.ButtonWithId("btnDeleteLocation_" + zeroBasedIndex), NavigationControlIconType.Delete);
				}
			}
		}

		public FirmsListPageWrapper ReturnToList()
		{
			Do(
				x => x.BrowserContext.SpanWithText("Firm Attorney List").ClickAndWaitForReactPageRenderToComplete(),

				x => x.WaitUntil(y=> FirmAttorneysListPageWrapper.Controls.SearchBox(y).IsVisible().IsTrue)
			);
			return new FirmsListPageWrapper(this);
		}


	}
}