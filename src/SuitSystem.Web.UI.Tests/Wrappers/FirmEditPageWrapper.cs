using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class FirmEditPageWrapper : DoPageWrapper<FirmEditPageWrapper.PageDoActionWrapper, FirmEditPageWrapper>
	{
		public FirmEditPageWrapper(IPageWrapper pageWrapper)
			: base(pageWrapper.BrowserContext)
		{
		}

		public class PageDoActionWrapper : DoActionWrapperBase
		{
			public TextBoxAndLabelWrapper Name => Controls.Name(BrowserContext);
			public ReactNavigationControlWrapper AddLocationButton => Controls.AddLocationButton(BrowserContext);
			public ReactNavigationControlWrapper NewButton => Controls.NewButton(BrowserContext);
			public ReactNavigationControlWrapper SaveButton => Controls.SaveButton(BrowserContext);

			public ReactNavigationControlWrapper EditRowButton(int zeroBasedIndex) => Controls.List.EditRowButton(BrowserContext, zeroBasedIndex);
			public ReactNavigationControlWrapper DeleteRowButton(int zeroBasedIndex) => Controls.List.DeleteRowButton(BrowserContext, zeroBasedIndex);
		}

		public FirmsListPageWrapper ReturnToList()
		{
			Do(
				x => x.BrowserContext.SpanWithText("Firm List").ClickAndWaitForReactPageRenderToComplete(),

				x => x.WaitUntil(y=> FirmsListPageWrapper.Controls.SearchBox(y).IsVisible().IsTrue)
			);
			return new FirmsListPageWrapper(this);
		}
		
		public FirmEditPageAddLocationModalWrapper AddLocation(string locationName="Main", string street= "700 Jeffrey Way", string zipCode= "78665")
		{


			Do(
	x => x.AddLocationButton.Click()
			)
			.UiState(
				x => FirmEditPageAddLocationModalWrapper.Controls.LocationName(x).ShouldBeVisible()
			);

			var location = new FirmEditPageAddLocationModalWrapper(this);
			location.Do(
				x => x.LocationName.SetTo(locationName),
				x => x.Address.Street.SetTo(street),
				x => x.Address.ZipCode.SetTo(zipCode).Blur()
			);

			return location;
		}

		public FirmEditPageEditLocationModalWrapper EditLocation(int zeroBasedIndex)
		{
			this.UiState(
				x=> Controls.List.EditRowButton(x, zeroBasedIndex).Click(),
				x=> x.WaitUntil(y=>FirmEditPageEditLocationModalWrapper.Controls.LocationName(y).IsVisible().IsTrue)
			);
			return new FirmEditPageEditLocationModalWrapper(this);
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
                    return new ReactNavigationControlWrapper(x.ButtonWithId("btnEditLocation_" + zeroBasedIndex), NavigationControlIconType.Edit);
                }
                public static ReactNavigationControlWrapper DeleteRowButton(IBrowserContext x, int zeroBasedIndex)
                {
                    return new ReactNavigationControlWrapper(x.ButtonWithId("btnDeleteLocation_" + zeroBasedIndex), NavigationControlIconType.Delete);
                }
            }
        }
    }
}