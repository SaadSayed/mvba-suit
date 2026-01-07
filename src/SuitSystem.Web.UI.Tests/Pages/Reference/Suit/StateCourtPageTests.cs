using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Suit
{
	[UsedImplicitly]
	public class StateCourtPageTests
	{
		[TestFixture]
		public class StateCourtPageTestsWithPermissionToChangeLookupData : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private string _courtNumber;
			private string _courtNumber2;
			private string _id;

			[Test][Retry(2)]
			public void Should_be_able_to_change_the_court_number()
			{
				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.AddNew()
					.SetCourtNumber(_courtNumber)
					.UiState(
						x => x.DropDownListWithLabel("Type:").SelectAnyOptionExcept("Select"),
						x => x.MultiSelectWithLabel("Counties:").Select("Anderson")
					)
					.Save()
					.UiState(
						x => x.InputWithLabel("Court Number:").ShouldBeEqualTo(_courtNumber)
					)
					.SetCourtNumber(_courtNumber2)
					.UiState(
						x =>
						{
							x.WaitUntil(y => y.NavigationControlWithId("btnSave").IsVisible().IsTrue);
							x.NavigationControlWithId("btnSave").ClickAndWaitForAngular();
						}
					)
					.UiState(
						x => x.InputWithLabel("Court Number:").ShouldBeEqualTo(_courtNumber2)
					)
					.Delete();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_create_a_new_State_Court()
			{
				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.AddNew()
					.SetCourtNumber(_courtNumber)
					.UiState(
						x => x.DropDownListWithLabel("Type:").SelectAnyOptionExcept("Select")
					)
					.Save()
					.SetCourtNumber(_courtNumber);
			}

			[Test][Retry(2)]
			public void Adding_a_new_state_source_when_one_with_same_number_and_court_type_exists_should_get_an_error_message()
			{
				Start
					.OnHomePage()
					.Menu()
					.Reference()
					.StateCourts()
					.AddNew()
					.SetCourtNumber(_courtNumber)
					.SetCourtType(CourtType.CountyCourtAtLaw)
					.SelectCounties("Anderson")
					.Save()
					.ReturnToStateCourtList()
					.AddNew()
					.SetCourtNumber(_courtNumber)
					.SetCourtType(CourtType.CountyCourtAtLaw)
					.SelectCounties("Austin")
					.Save("State Court with same Court Number, Court Type pair already exists");
			}

			[Test][Retry(2)]
			public void Should_be_able_to_delete_a_State_Court_from_the_edit_page()
			{
				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.AddNew()
					.SetCourtNumber(_courtNumber)
					.UiState(
						x => x.DropDownListWithLabel("Type:").SelectAnyOptionExcept("Select"),
						x => x.MultiSelectWithLabel("Counties:").Select("Anderson")
					)
					.Save()
					.SetCourtNumber(_courtNumber)
					.Delete();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_delete_a_State_Court_from_the_list_page()
			{
				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.AddNew()
					.SetCourtNumber(_courtNumber)
					.UiState(
						x => x.DropDownListWithLabel("Type:").SelectAnyOptionExcept("Select")
					)
					.Save()
					.UiState(
						x => x.WaitUntil(y => !string.IsNullOrEmpty(y.GetHiddenDataValueWithId("id"))),
						x => _id = x.GetHiddenDataValueWithId("id")
					)
					.ReturnToStateCourtList()
					.UiState(
						x => x.ButtonWithText("Delete Checked").ShouldNotBeVisible(),
						x =>
						{
							var checkBox = x.CheckBoxWithNameAndDataAttribute("stateCourtIds", "id", _id);
                            checkBox?.ClickAndWaitForAngular();
                        }
					)
					.DeleteChecked();
			}

			protected override void AfterEachTest()
			{
                ExecuteRawSql(@"delete scc
from [statecourtcounty] scc
join [StateCourt] sc on scc.StateCourt_id = sc.Id
where sc.CourtNumber = '" + _courtNumber + "'");
                
                ExecuteRawSql("Delete from [statecourt] where courtNumber = '" + _courtNumber + "'");

                ExecuteRawSql(@"delete scc
from [statecourtcounty] scc
join [StateCourt] sc on scc.StateCourt_id = sc.Id
where sc.CourtNumber = '" + _courtNumber2 + "'");

                ExecuteRawSql("Delete from [statecourt] where courtNumber = '" + _courtNumber2 + "'");

				base.AfterEachTest();
			}

			protected override void BeforeEachTest()
			{
				var random = new Random();
				_courtNumber = "99" + random.Next(100, 499);

				_courtNumber2 = "99" + random.Next(500, 999);
				base.BeforeEachTest();
			}
		}

		[TestFixture]
		public class StateCourtPageTestsWithoutPermissionToChangeLookUpData : BaseBrowserTestWithoutCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void StateCourtListTest()
			{
				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.UiState(
						x => x.CheckBoxesWithName("stateCourtIds").All(y => y.IsVisible().IsFalse).ShouldBeTrue(),
						x => StateCourtListPageWrapper.Controls.New(x).ShouldNotBeVisible(),
						x => StateCourtListPageWrapper.Controls.DeleteChecked(x).ShouldNotBeVisible()
					);
			}
		}
	}
}