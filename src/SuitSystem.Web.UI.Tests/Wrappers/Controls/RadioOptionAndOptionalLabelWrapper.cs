using System;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class RadioOptionAndOptionalLabelWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly string _label;
		private readonly string _name;
		private readonly string _value;
		private readonly string _id;

        // ReSharper disable once UnusedParameter.Local
        public RadioOptionAndOptionalLabelWrapper(IBrowserContext browserContext, string label = null, string name = null, string value = null, string id = null, bool waitForReactOnChange=false)
		{
			if (id is null && label is null && name is null && value is null)
			{
				throw new ArgumentException("Must provide 'id' or ('label' or 'name') with 'value' to " + GetType().Name);
			}
			_browserContext = browserContext;
			_label = label;
			_name = name;
			_value = value;
			_id = id;
		}

		public RemoteWebElementWrapper Element => RadioOption().Element;
		public string HowFound => RadioOption().HowFound;

		// ReSharper disable once MemberCanBePrivate.Global
		public LabelWrapper Label()
		{
			if (_label is null)
			{
				throw new Exception("Can't get Label without label text.");
			}
			return _browserContext.LabelWithText(_label);
		}

		public SpanWrapper RequiredSpan()
		{
			var nameOrLabel = _name ?? Label().For;
			return _browserContext.SpanWithId("span_" + nameOrLabel + "_required");
		}

		public void SelectIt()
		{
			RadioOption().SelectIt();
		}

		public void UnselectIt()
		{
			RadioOption().UnselectIt();
		}

		public void ShouldBeSelected()
		{
			RadioOption().ShouldBeSelected();
		}

		public void ShouldNotBeSelected()
		{
			RadioOption().ShouldNotBeSelected();
		}

		private RadioOptionWrapper RadioOption()
		{
            if (!(_id is null))
            {
                return _browserContext.RadioOptionWithId(_id);
            }

            if (!(_name is null) && !(_value is null))
            {
                return _browserContext.RadioOptionWithNameAndValue(_name, _value);
            }

            return _browserContext.RadioOptionWithLabel(_label);
        }

		public IReadOnlyBooleanState IsVisible()
		{
			return RadioOption().IsVisible();
		}

		public BooleanState SelectedState()
		{
			return RadioOption().SelectedState();
		}
	}
}