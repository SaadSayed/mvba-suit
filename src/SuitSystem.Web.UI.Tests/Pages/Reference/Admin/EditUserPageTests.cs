using System;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Admin
{
	[UsedImplicitly]
	public class EditUserPageTests
	{
		[TestFixture]
		public class Edit_user_field_storage_tests : BaseBrowserTestWithIsAdminAndCanChangeLookupDataPermission
		{
			private static Func<IBrowserContext, bool> WaitForEfilingEmailToBeVisible()
			{
				return x => UserEditPageWrapper.Controls.EfilingEmail(x).IsVisible().IsTrue;
			}

			[Test][Retry(2)]
			public void Given_can_request_mass_mail_is_checked__should_retain_the_change_when_the_page_reloads()
			{
				Start
					.OnHomePage().Menu().Reference().Users()
					.EditFirstUser()
					.UiState(
						x => UserEditPageWrapper.Controls.CanRequestMassMail(x).CheckIt()
					)
					.Save()
					.RefreshAndWaitUntil(WaitForEfilingEmailToBeVisible())
					.UiState(
						x => UserEditPageWrapper.Controls.CanRequestMassMail(x).ShouldBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Given_can_request_mass_mail_is_unchecked__should_retain_the_change_when_the_page_reloads()
			{
				Start
					.OnHomePage().Menu().Reference().Users()
					.EditFirstUser()
					.UiState(
						x => UserEditPageWrapper.Controls.CanRequestMassMail(x).UncheckIt()
					)
					.Save()
					.RefreshAndWaitUntil(WaitForEfilingEmailToBeVisible())
					.UiState(
						x => UserEditPageWrapper.Controls.CanRequestMassMail(x).ShouldNotBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Given_the_efiling_email_address_is_changed__should_retain_the_change_when_the_page_reloads()
			{
				Start
					.OnHomePage().Menu().Reference().Users()
					.EditFirstUser()
					.UiState(
						x => UserEditPageWrapper.Controls.EfilingEmail(x).SetTo("a@b.com")
					)
					.Save()
					.RefreshAndWaitUntil(WaitForEfilingEmailToBeVisible())
					.UiState(
						x => UserEditPageWrapper.Controls.EfilingEmail(x).ShouldBeEqualTo("a@b.com")
					);
			}

			[Test][Retry(2)]
			public void Given_the_efiling_password_is_changed__should_retain_the_change_when_the_page_reloads()
			{
				Start
					.OnHomePage().Menu().Reference().Users()
					.EditFirstUser()
					.ChangeEFileTexasPassword("test")
					.Save()
					.RefreshAndWaitUntil(WaitForEfilingEmailToBeVisible())
					.UiState(
						x => UserEditPageWrapper.Controls.ShowPassword(x).CheckIt(),
						x => UserEditPageWrapper.Controls.EfilingPassword(x).ShouldBeEqualTo("test")
					);
			}
		}
	}
}