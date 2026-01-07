using System;
using System.Diagnostics;

using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public abstract class DoPageWrapper<T,TPageWrapper> : IPageWrapper
		where T : DoActionWrapperBase, new()
	{
		protected DoPageWrapper(IBrowserContext browserContext)
		{
			BrowserContext = browserContext;
		}
		public IBrowserContext BrowserContext  { get; }

        [DebuggerHidden]
		public TPageWrapper Do(params Action<T>[] actions)
		{
			var target = new T();
			target.SetBrowserContext(BrowserContext);
			foreach (var action in actions)
			{
				action.Invoke(target);
			}
			return (TPageWrapper)(object)this;
		}
	}

}