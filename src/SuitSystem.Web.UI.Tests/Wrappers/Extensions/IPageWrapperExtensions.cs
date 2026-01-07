using System;
using System.Linq;

using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers.Extensions
{
	public static class IPageWrapperExtensions
	{
		public static MenuWrapper Menu(this IPageWrapper pageWrapper)
		{
			return new MenuWrapper(pageWrapper);
		}

		public static T RefreshAndWaitUntil<T>(this T pageWrapper, Func<IBrowserContext, bool> waitFor)
			where T : IPageWrapper
		{
			pageWrapper.BrowserContext.Browser.Navigate().Refresh();
			pageWrapper.BrowserContext.WaitUntil(x => waitFor(pageWrapper.BrowserContext));
			return pageWrapper;
		}

		public static HomePageWrapper ReturnToHomePage(this IPageWrapper pageWrapper)
		{
			pageWrapper.UiState(x => x.LinksWithClassName("navbar-brand").First().ClickAndWaitForAngular());
			return new HomePageWrapper(pageWrapper.BrowserContext);
		}
	}
}