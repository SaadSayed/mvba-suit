using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class PhoneNumberAndExtnFieldWrapper
	{
		private readonly string _phoneId;
		private readonly string _extnId;
		private readonly IBrowserContext _browserContext;

		public PhoneNumberAndExtnFieldWrapper(IBrowserContext browserContext, string phoneId)
		{
			_phoneId = phoneId;
			_extnId = _phoneId+ "_ext";
			_browserContext = browserContext;
		}

		public PhoneNumberFieldWrapper Number => new PhoneNumberFieldWrapper(_phoneId, _browserContext);
		public TextBoxWrapper Extn => _browserContext.TextBoxWithId(_extnId);

	}
}