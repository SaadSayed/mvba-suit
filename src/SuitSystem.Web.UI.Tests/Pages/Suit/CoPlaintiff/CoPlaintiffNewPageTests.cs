using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.CoPlaintiff
{
	[TestFixture]
	public class CoPlaintiffNewPageTests : BaseBrowserTestWithAdminPermission
	{
		[Test][Retry(2)]
		public void Should_be_able_to_add_a_CoPlaintiff()
		{
			var commonCoPlaintiff = CoPlaintiffEditPageTests.CreateCommonCoPlaintiff();

			Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewCoPlaintiff()
				.UiState(
					x => x.Set("Co-Plaintiff:").SetTo(commonCoPlaintiff)
				)
				.Save();
		}
	}
}