using System;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class AngularDateFieldAndLabelWrapper
    {
        private readonly IBrowserContext _browserContext;
        private readonly string _label;

        public AngularDateFieldAndLabelWrapper(IBrowserContext browserContext, string label)
        {
            _label = label;
            _browserContext = browserContext;
        }

        public AngularDateFieldAndLabelWrapper SetTo(string dateString)
        {
            var textBoxWrapper = Get();
            textBoxWrapper.SetTo(dateString);
            return this;
        }

        public void Blur()
        {
            Get().Blur();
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