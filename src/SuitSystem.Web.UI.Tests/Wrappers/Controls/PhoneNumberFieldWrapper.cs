using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

using NUnit.Framework;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class PhoneNumberFieldWrapper
    {
        private readonly string _phoneId;
        private readonly IBrowserContext _browserContext;
        public PhoneNumberFieldWrapper(string phoneId, IBrowserContext browserContext)
        {
            _phoneId = phoneId;
            _browserContext = browserContext;
        }

        public void SetTo(string value)
        {
            if (value.StartsWith(" "))
            {
                Assert.Fail("Don't add an initial space to the phone number value, let the wrapper do it");
            }
            // react needs an initial space in these fields. This wrapper inserts that so we don't have to do it in every test
            Get().SetTo(" " + value);
        }

        public void ShouldBeEqualTo(string value)
        {
            Get().ShouldBeEqualTo(value);
        }

        public void ShouldHaveFocus()
        {
            Get().ShouldHaveFocus();
        }

        private TextBoxWrapper Get()
        {
            return _browserContext.TextBoxWithId(_phoneId);
        }

        public BooleanState HasFocus()
        {
            return Get().HasFocus();
        }
    }
}