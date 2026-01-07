using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Home
{
	[UsedImplicitly]
	public class HomePageTests
	{
		[TestFixture]
		public class When_on_the_Home_page : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_the__Batches__menu_link_is_clicked__should_go_to_the_Batch_List_page()
			{
				Start.OnHomePage().Menu().Batches();
			}

			[Test][Retry(2)]
			public void Given_the__Search__Cases__menu_link_is_clicked__should_go_to_the_Case_List_page()
			{
				Start.OnHomePage().Menu().SearchCases();
			}
		}
	}
}