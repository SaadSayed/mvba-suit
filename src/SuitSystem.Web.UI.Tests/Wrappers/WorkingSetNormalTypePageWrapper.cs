using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class WorkingSetNormalTypePageWrapper : IPageWrapper
	{
		public WorkingSetNormalTypePageWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }


		public DismissalsAndReleasesDocumentDetailsPageWrapper GenerateReleaseOfLisPendens()
		{
			this.UiState(x =>
			{
				x.WaitForSpinnerToHide();
				x.NavigationControlWithText("Generate Release of Lis Pendens").ClickAndWaitForAngular();
				x.DropDownListWithLabel("Signing Attorney: ").SetTo("Craig Morgan");
			});
			return new DismissalsAndReleasesDocumentDetailsPageWrapper(this, null);
		}

        public WorkingSetNormalTypeSortPageWrapper Sort()
        {
            this.UiState(x => Controls.Sort(x).ClickAndWait(y => WorkingSetNormalTypeSortPageWrapper.Controls.SelectSortEntitiesDiv(x).IsVisible().IsTrue));
            return new WorkingSetNormalTypeSortPageWrapper(this);
        }

        public class Controls
        {
            public static AngularNavigationControlWrapper Sort(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkSortCases"));
            }
        }
	}
}