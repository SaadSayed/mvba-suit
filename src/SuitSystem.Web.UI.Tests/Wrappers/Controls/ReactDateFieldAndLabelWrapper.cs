using System;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class ReactDateFieldAndLabelWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly string _label;

		public ReactDateFieldAndLabelWrapper(IBrowserContext browserContext, string label)
		{
			_label = label;
			_browserContext = browserContext;
		}

		public ReactDateFieldAndLabelWrapper SetTo(string dateString)
		{
			_browserContext.ButtonsWithClassName("react-datepicker__close-icon").FirstOrDefault()?.Click();
			var textBoxWrapper = Get();
			textBoxWrapper.SetTo(dateString);
			return this;
		}

		public void Blur()
		{
			Get().Element.SendKeys(OpenQA.Selenium.Keys.Escape); // so the popup closes
		}

		public void ShouldBeEqualTo(string str)
		{
			Get().ShouldBeEqualTo(str);
		}

		private TextBoxWrapper Get()
		{
			return _browserContext.InputWithLabel(_label).AsTextBox();
		}

        public LabelWrapper Label()
        {
            if (_label is null)
            {
                throw new Exception("Can't get Label without label text.");
            }
            return _browserContext.LabelWithText(_label);
        }
    }
}