using System.Collections.Generic;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class DropDownListAndLabelWrapper : IDocumentSelectionPageWrapper, IAmInputThatCanBeChanged, IAmSelectionInput
	{
		private readonly IBrowserContext _browserContext;
		private readonly string _label;

		public DropDownListAndLabelWrapper(IBrowserContext browserContext, string label)
		{
			_label = label;
			_browserContext = browserContext;
		}

		public IEnumerable<OptionWrapper> Options => List().Options;

		public IBrowserContext BrowserContext => _browserContext;
		public RemoteWebElementWrapper Element => List().Element;
		public string HowFound => List().HowFound;
		public string Id => List().Id;
		public string Name => List().Name;
        public bool Rendered => List().Options.Count() > 1; // first one is the place holder

        public LabelWrapper Label()
		{
			return _browserContext.LabelWithText(_label);
		}

		public SpanWrapper RequiredSpan()
		{
			return _browserContext.SpanWithId("span_"+Label().For+"_required");
		}

		public void SelectAnyOptionExcept(string text)
		{
			List().SelectAnyOptionExcept(text);
		}

		public void SelectedOptionShouldBeEqualTo(string text)
		{
			List().SelectedOptionShouldBeEqualTo(text);
		}

		public void SetTo(string text)
		{
			List().SetTo(text);
		}

        private DropDownListWrapper List()
		{
			return _browserContext.DropDownListWithLabel(_label);
		}

		public bool HasOption(string optionTextOrValue)
		{
			return List().HasOption(optionTextOrValue);
		}

		public void Select(string text)
		{
			List().Select(text);
		}
	}
}