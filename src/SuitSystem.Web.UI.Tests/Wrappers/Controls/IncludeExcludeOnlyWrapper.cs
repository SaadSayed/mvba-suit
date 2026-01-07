using System;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class IncludeExcludeOnlyWrapper
	{
		private readonly Func<RadioOptionWrapper> _getExclude;
		private readonly Func<RadioOptionWrapper> _getInclude;
		private readonly Func<RadioOptionWrapper> _getOnly;

		public IncludeExcludeOnlyWrapper(
			IBrowserContext browserContext,
			Func<RadioOptionWrapper> getInclude,
			Func<RadioOptionWrapper> getExclude,
			Func<RadioOptionWrapper> getOnly
		)
		{
			_getInclude = getInclude;
			_getExclude = getExclude;
			_getOnly = getOnly;
			BrowserContext = browserContext;
		}

		public RadioOptionWrapper Exclude => _getExclude();

		public RadioOptionWrapper Include => _getInclude();

		public RadioOptionWrapper Only => _getOnly();

		public IBrowserContext BrowserContext { get; }

		public IncludeExcludeOnlyWrapper SetTo(IncludeExcludeOnly option)
		{
			if (option == IncludeExcludeOnly.Include)
			{
				Include.ScrollToIt(150);
				Include.SelectIt();
			}
			else if (option == IncludeExcludeOnly.Exclude)
			{
				Include.ScrollToIt(150);
				Exclude.SelectIt();
			}
			else if (option == IncludeExcludeOnly.Only)
			{
				Include.ScrollToIt(150);
				Only.SelectIt();
			}
			return this;
		}
	}
}