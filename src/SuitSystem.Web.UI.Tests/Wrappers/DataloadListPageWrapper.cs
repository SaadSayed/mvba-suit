using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class DataloadListPageWrapper : IPageWrapper
	{
		public DataloadListPageWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }

		public static class Controls
		{
			public static AngularNavigationControlWrapper NewButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithText("New"));
			}
		}
	}
}