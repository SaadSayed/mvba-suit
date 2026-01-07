using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.Dataload
{
	[UsedImplicitly]
	public class DataloadListTests
	{
		[TestFixture]
		public class When_list_page_loads : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_show_the__New__button()
			{
				WithPermissionToManageDataloads();

				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.Dataloads()
					.UiState(
						x => DataloadListPageWrapper.Controls.NewButton(x).IsVisible().ShouldBeTrue()
					);
			}
		}
	}
}