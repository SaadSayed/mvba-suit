using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class ReactAddressFieldWrapper
    {
        private readonly string _prefix;
        private readonly IBrowserContext _browserContext;

        public ReactAddressFieldWrapper(IBrowserContext browserContext, string prefix = "Mailing")
        {
            _prefix = prefix;
            _browserContext = browserContext;
        }

        public ReactDropDownListWrapper Country => new ReactDropDownListWrapper(_browserContext, id:(string.IsNullOrEmpty(_prefix) ? "" : _prefix ) + "Country");
        public TextBoxWrapper CareOf => _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "CareOf");
        public IAmGenericInputThatCanBeChanged Street => _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "Street");
        public IAmGenericInputThatCanBeChanged City => _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "City");
        public ReactDropDownListWrapper State => new ReactDropDownListWrapper(_browserContext, id: (string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "State");
        public ReactAccumailedAddressZipCodeWrapper ZipCode => new ReactAccumailedAddressZipCodeWrapper(_prefix, _browserContext);
        public TextBoxWrapper ZipPlus => _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "ZipPlus");

        public SpanWrapper AccumailedStreet => _browserContext.SpanWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "AccumailedStreet");
        public SpanWrapper AccumailedCity => _browserContext.SpanWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "AccumailedCity");

        public ReactNavigationControlWrapper ClearButton => new ReactNavigationControlWrapper(_browserContext.ButtonWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "ClearButton"), NavigationControlIconType.Clear);
        public TextBoxWrapper County => _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "County");
        public TextBoxWrapper PostalCode => _browserContext.TextBoxWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "PostalCode");
        public ButtonWrapper AcceptAccumailedCity => _browserContext.ButtonWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "AcceptAccumailedCity");
        public ButtonWrapper AcceptAccumailedStreet => _browserContext.ButtonWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "AcceptAccumailedStreet");
        public SpanWrapper ErrorStreet => _browserContext.SpanWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "Street-error");
        public SpanWrapper ErrorCity => _browserContext.SpanWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "City-error");
        public SpanWrapper ErrorState => _browserContext.SpanWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "State-error");
        public SpanWrapper ErrorZipCode => _browserContext.SpanWithId((string.IsNullOrEmpty(_prefix) ? "" : _prefix) + "ZipCode-error");
    }
}