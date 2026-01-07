using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Case
{
	[UsedImplicitly]
	public class CaseListPageTests
	{
		[TestFixture]
		public class When_on_the_Case_list_page : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_the__Add_Case__link_is_clicked_and_required_fields_are_populated__should_arrive_on_the_New_Case_page()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save();
			}
		}
	}
}