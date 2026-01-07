using System;
using System.Threading;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class ReactAccumailedAddressZipCodeWrapper
    {
        private readonly string _prefix;
        private readonly IBrowserContext _browserContext;

        public ReactAccumailedAddressZipCodeWrapper(string prefix, IBrowserContext browserContext)
        {
            _prefix = prefix;
            _browserContext = browserContext;
        }

        public ReactAccumailedAddressZipCodeWrapper SetTo(string value)
        {
            var amGenericInputThatCanBeChanged = Get();
            amGenericInputThatCanBeChanged.Element.Clear();
            amGenericInputThatCanBeChanged.SetTo(value).Blur().WaitUntil(x=> Get().Element.Enabled); // leave the field to trigger accumail
            amGenericInputThatCanBeChanged.Focus(); // then focus on it again
            return this;
        }

        private IAmGenericInputThatCanBeChanged Get()
        {
            return _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "ZipCode");
        }

        public ReactAccumailedAddressZipCodeWrapper Blur()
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

        public IReadOnlyBooleanState Exists()
        {
            return Get().Exists();
        }

        public IAmGenericInputThatCanBeChanged ShouldNotBeVisible()
        {
            return Get().ShouldNotBeVisible();
        }
    }
}