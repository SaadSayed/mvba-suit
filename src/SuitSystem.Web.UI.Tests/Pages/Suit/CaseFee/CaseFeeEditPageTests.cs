using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.CaseFee
{
	[TestFixture]
	public class CaseFeeEditPageTests : BrowserTestBase
	{

		[Test][Retry(2)]
		public void Given_the__Delete__button_is_clicked__should_delete_the_case_fee()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewCaseFee()
				.UiState(
					x => x.InputWithLabel("Case Fee Type: ").SetTo(SuitCaseFeeType.CourtCosts.Description)
				)
				.Save()
				.Delete()
				.UiState(
					x => x.is_on_Detail_page<Core.Domain.Case>(),
					x => x.get_delete_success_message_angular<Core.Domain.CaseFee>()
					)
				;
		}
	}
}