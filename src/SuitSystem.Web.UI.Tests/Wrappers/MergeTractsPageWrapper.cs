using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class MergeTractsPageWrapper : IPageWrapper
	{
		public MergeTractsPageWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }

        public class Controls
        {
            public static AngularNavigationControlWrapper Merge(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Merge"));
            }
        }
	}
}