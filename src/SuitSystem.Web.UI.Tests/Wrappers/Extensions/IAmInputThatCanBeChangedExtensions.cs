using System.Linq;

using FluentBrowserAutomation;

using OpenQA.Selenium;

namespace SuitSystem.Web.UI.Tests.Wrappers.Extensions
{
	public static class IAmInputThatCanBeChangedExtensions
	{
		public static IAmInputThatCanBeChanged Tab(this IAmInputThatCanBeChanged element, int numberOfTabs=1)
		{
			var toSend = string.Join("",Enumerable.Repeat(Keys.Tab, numberOfTabs));
			element.Element.SendKeys(toSend);
			element.BrowserContext.WaitForPendingRequests();
			return element;
		}
		public static IAmInputThatCanBeChanged Newline(this IAmInputThatCanBeChanged element)
		{
			element.Element.SendKeys(Keys.Enter);
			element.BrowserContext.WaitForPendingRequests();
			return element;
		}
		public static IAmInputThatCanBeChanged TabNewline(this IAmInputThatCanBeChanged element)
		{
			var toSend = Keys.Tab + Keys.Enter;
			element.Element.SendKeys(toSend);
			element.BrowserContext.WaitForPendingRequests();
			return element;
		}
	}
}