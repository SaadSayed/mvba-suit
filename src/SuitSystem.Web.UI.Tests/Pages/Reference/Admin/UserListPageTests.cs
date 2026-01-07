using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Admin
{
	[UsedImplicitly]
	public class UserListPageTests
	{
		[TestFixture]
		public class When_asked_to_view_the_list_page : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void Should_not_check__Show_all_users__by_default()
			{
				Start
					.OnHomePage().Menu().Reference().Users()
					.UiState(
						x => x.CheckBoxWithId("showAllUsers").ShouldNotBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Should_not_show_inactive_users_by_default()
			{
				Start
					.OnHomePage().Menu().Reference().Users()
					.UiState(
						x => x.ListWithId("lstUsers")
							.RowWithId("li_15762748")
							.Exists().ShouldBeFalse()
					);
			}

			[Test][Retry(2)]
			public void Given__Show_All_Users__is_checked__Should_show_and_uniquely_mark_inactive_users_and_check__Show_All_Users()
			{
				Start
					.OnHomePage().Menu().Reference().Users()
					.UiState(
						x => x.CheckBoxWithId("showAllUsers").CheckIt(),
						x => x.WaitForPendingRequests(),
						x => x.WaitForSpinnerToHide()
					)
					.UiState(
						x =>
						{
							var rowOfInactiveUser = x.ListWithId("lstUsers")
								.Rows()
								.FirstOrDefault(y => y.Text() == "Amber Wood - Bryan (" + ListUsersAngular.InactiveUserText + ")");
							rowOfInactiveUser.ShouldNotBeNull();
							rowOfInactiveUser.Exists().ShouldBeTrue();
							// ReSharper disable once PossibleNullReferenceException
							rowOfInactiveUser.Text().Contains(ListUsersAngular.InactiveUserText).ShouldBeTrue();
						});
			}
		}
	}
}