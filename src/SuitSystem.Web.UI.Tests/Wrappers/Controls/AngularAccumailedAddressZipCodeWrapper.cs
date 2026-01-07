using System;
using System.Threading;

using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class AngularAccumailedAddressZipCodeWrapper
    {
        private readonly string _prefix;
        private readonly IBrowserContext _browserContext;

        public AngularAccumailedAddressZipCodeWrapper(string prefix, IBrowserContext browserContext)
        {
            _prefix = prefix;
            _browserContext = browserContext;
        }

        public AngularAccumailedAddressZipCodeWrapper SetTo(string value)
        {
            Get().SetTo(value).Blur(); // leave the field to trigger accumail
            Get().Focus(); // then focus on it again
            return this;
        }

        private IAmGenericInputThatCanBeChanged Get()
        {
            return _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix + "_") + "zipCode");
        }

        public AngularAccumailedAddressZipCodeWrapper Blur()
        {
            Get().Blur();
            new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(2)); // wait for accumail, would be better to wait for the result message if we could
            return this;
        }

        public void ShouldBeEqualTo(string value)
        {
            Get().ShouldBeEqualTo(value);
        }

        public void ShouldHaveFocus()
        {
            Get().ShouldHaveFocus();
        }

        public bool HasTextValue(string value)
        {
            return Get().HasTextValue(value);
        }

        public string Text()
        {
            return Get().Text();
        }
    }
}