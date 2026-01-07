using System;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class LinkThatOpensInNewTab
	{
		private readonly LinkWrapper _linkWrapper;

		public LinkThatOpensInNewTab(LinkWrapper linkWrapper)
		{
			_linkWrapper = linkWrapper;
		}

		public void Click(Func<IBrowserContext,bool> verifySwitchToNewPageWorked)
		{
			_linkWrapper.ClickAndWaitForAngular();
			_linkWrapper.BrowserContext.WaitUntil(x =>
			{
				var lastTab = x.Browser.WindowHandles.Last();
				x.Browser.Close();
				x.Browser.SwitchTo().Window(lastTab);
				return true;
			});
			_linkWrapper.BrowserContext.WaitUntil(verifySwitchToNewPageWorked);
			_linkWrapper.BrowserContext.WaitForPendingRequests();
		}

		public IReadOnlyBooleanState Exists()
		{
			return _linkWrapper.Exists();
		}
	}
}