using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class AngularAddressFieldWrapper
	{
		private readonly string _prefix;
		private readonly IBrowserContext _browserContext;

		public AngularAddressFieldWrapper(string prefix, IBrowserContext browserContext)
		{
			_prefix = prefix;
			_browserContext = browserContext;
		}

		public DropDownListWrapper Country => _browserContext.DropDownListWithId(_prefix + "_" + "country");
		public TextBoxWrapper CareOf => _browserContext.TextBoxWithId(_prefix + "_careOf");
		public IAmGenericInputThatCanBeChanged Street => _browserContext.TextBoxWithId(_prefix + "_street");
		public IAmGenericInputThatCanBeChanged City => _browserContext.TextBoxWithId(_prefix + "_city");
		public DropDownListWrapper State => _browserContext.DropDownListWithId(_prefix + "_state");
		public AngularAccumailedAddressZipCodeWrapper ZipCode => new AngularAccumailedAddressZipCodeWrapper(_prefix, _browserContext);
		public TextBoxWrapper ZipPlus => _browserContext.TextBoxWithId(_prefix + "_zipPlus");

		public SpanWrapper AccumailedStreet => _browserContext.SpanWithId(_prefix + "_" + "accumailedStreet");
		public SpanWrapper AccumailedCity => _browserContext.SpanWithId(_prefix + "_" + "accumailedCity");

		public INavigationControl ClearButton => _browserContext.ButtonWithId(_prefix + ".Clear");
		public TextBoxWrapper County => _browserContext.TextBoxWithId(_prefix + "_" + "county");
		public TextBoxWrapper PostalCode => _browserContext.TextBoxWithId(_prefix + "_" + "postalCode");
	}
}