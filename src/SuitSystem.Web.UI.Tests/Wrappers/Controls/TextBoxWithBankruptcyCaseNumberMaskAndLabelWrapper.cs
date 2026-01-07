using System;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using NUnit.Framework;

using OpenQA.Selenium;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class TextBoxWithBankruptcyCaseNumberMaskAndLabelWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly string _label;
		private string _id;

		public TextBoxWithBankruptcyCaseNumberMaskAndLabelWrapper(IBrowserContext browserContext, string label = null, string id = null)
		{
			if (label is null && id is null)
			{
				throw new ArgumentException("Must provide at least 'id' or 'label' to " + GetType().Name);
			}
			_label = label;
			_id = id;
			_browserContext = browserContext;
		}

		public void SetTo(string rawNumber)
		{
			var digits = new string(rawNumber.Where(char.IsDigit).ToArray());
			var element = TextBox().Element;
			element.Clear();
			element.SendKeys(Keys.End);
			element.SendKeys(digits); // work around js issue bugz: 51608
		}

		public void ShouldBeEqualTo(string formattedNumber)
		{
			if (!formattedNumber.Contains("-"))
			{
				Assert.Fail("Comparison string must be formatted like: 13-31231");
			}
			TextBox().ShouldBeEqualTo(formattedNumber);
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
	}
}