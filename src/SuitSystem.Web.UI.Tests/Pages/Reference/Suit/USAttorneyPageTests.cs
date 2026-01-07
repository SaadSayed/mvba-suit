using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Suit
{
	[UsedImplicitly]
	public class USAttorneyPageTests
	{
		[TestFixture]
		public class USAttorneyPageTestsWithoutPermissionToChangeLookUpData : BaseBrowserTestWithoutCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void When_asked_for_the_list_of_US_attorneys_without_permission_to_view_them__should_get_error_message()
			{
				Start
					.OnHomePage().Menu().Reference()
					.UiState(
						x => MenuReferenceWrapper.Controls.USAttorneys(x).IsVisible().ShouldBeFalse()
					)
					.UiState(
						x => x.NavigateTo(Core.Constants.Routes.UsAttorneys()),
						x => x.WaitForSpinnerToHide(),
						x => x.WaitForPendingRequests(),
						x => x.Should_have_Error_message("You do not have permission to list U.S. attorneys.")					
						);
			}
		}

		[TestFixture]
		public class USAttorneyPageTestsWithPermissionToChangeLookupData : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private string _id;

			[Test][Retry(2)]
			public void Should_be_able_to_create_a_new_US_Attorney()
			{
				const string careOf = "careOf";
				const string careOf2 = "careOf2";

				Start
					.OnHomePage().Menu().Reference().USAttorneys()
					.AddNew()
					.UiState(
						x => x.DropDownListWithLabel("District:").Select("Eastern"),
						x => x.TextBoxWithLabel("Division:").SetTo("China"),
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.CareOf(x).SetTo(careOf),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.CountyName(x).ShouldBeEqualTo("Williamson"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.Save()
					.UiState(
						x => AddressWrapper.Controls.Generic.CareOf(x).ShouldBeEqualTo(careOf)
					)
					.UiState(
						x => AddressWrapper.Controls.Generic.CareOf(x).SetTo(careOf2)
					)
					.Save()
					.UiState(
						x => AddressWrapper.Controls.Generic.CareOf(x).ShouldBeEqualTo(careOf2)
					)
					.UiState(x => x.ButtonWithText("Download Label").Exists().ShouldBeTrue())
					.Delete();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_delete_a_US_Attorney_that_was_just_added()
			{
				const string careOf = "careOf";

				Start
					.OnHomePage().Menu().Reference().USAttorneys()
					.AddNew()
					.UiState(
						x => x.DropDownListWithLabel("District:").Select("Eastern"),
						x => x.TextBoxWithLabel("Division:").SetTo("China"),
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.CareOf(x).SetTo(careOf),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.CountyName(x).ShouldBeEqualTo("Williamson"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.Save()
					.UiState(
                        x => x.WaitUntil(y => !string.IsNullOrEmpty(y.GetHiddenDataValueWithId("id"))),
						x => _id = x.GetHiddenDataValueWithId("id"),
						x => AddressWrapper.Controls.Generic.CareOf(x).ShouldBeEqualTo(careOf)
					)
					.ReturnToUSAttorneysList()
					.UiState(
						x => x.ButtonWithText("Download Labels").ShouldNotBeVisible(),
						x => x.ButtonWithText("Add New").ShouldNotBeVisible(),
						x => x.ButtonWithText("Delete Checked").ShouldNotBeVisible(),
						x =>
						{
							var checkBox = x.CheckBoxWithNameAndDataAttribute("usAttorneyIds", "id", _id);
                            checkBox?.ClickAndWaitForAngular();
                        },
						x => x.ButtonWithText("Download Labels").ShouldBeVisible()
					)
					.DeleteChecked();
			}

			protected override void BeforeEachTest()
			{
				var unitOfWork = IoCUtility.GetInstance<IUnitOfWork>();
				var session = unitOfWork.CurrentSession;
				var command = session.Connection.CreateCommand();
                command.CommandText = "delete from [bankruptcycourt] where district = 'Eastern' and division = 'China';delete from [federalattorney] where district = 'Eastern' and division = 'China'";
                unitOfWork.CurrentTransaction.Enlist(command);
				command.ExecuteScalar();

				base.BeforeEachTest();
			}
		}
	}
}