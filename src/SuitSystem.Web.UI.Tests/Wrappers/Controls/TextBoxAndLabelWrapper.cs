using System;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using NUnit.Framework;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class TextBoxAndLabelWrapper : IAmGenericInputThatCanBeChanged
	{
		private readonly IBrowserContext _browserContext;
		private readonly string _label;
		private string _id;

		public TextBoxAndLabelWrapper(IBrowserContext browserContext, string label = null, string id = null)
		{
			if (label is null && id is null)
			{
				throw new ArgumentException("Must provide at least 'id' or 'label' to " + GetType().Name);
			}
			_label = label;
			_id = id;
			_browserContext = browserContext;
		}

		public IBrowserContext BrowserContext => _browserContext;
		public RemoteWebElementWrapper Element => TextBox().Element;
		public string HowFound => TextBox().HowFound;
		public string Id => _id ?? (_id = Label().For);
		public string Name => TextBox().Name;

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
			return _browserContext.SpanWithId("span_" + Label().For + "_required");
		}

		private TextBoxWrapper TextBox()
		{
			return !(_label is null) ? _browserContext.TextBoxWithLabel(_label) : _browserContext.TextBoxWithId(_id);
		}

		public void ShouldHaveRedOutline()
		{
			var @class = TextBox().Element.GetAttribute("class");
			if (string.IsNullOrEmpty(@class) || !@class.Contains("error-text-box"))
			{
				Assert.Fail(HowFound+" should have a red outline.");
			}
		}

		public void ShouldHaveTextValue(string text)
		{
			TextBox().ShouldHaveTextValue(text);
		}
		public void ShouldContain(string text)
		{
			TextBox().Text().ToString().ShouldContain(text);
		}
	}
}