using System;
using System.Linq;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Settings.Setting
{
	[UsedImplicitly]
	public class SettingPageTests
	{
		[TestFixture]
		public class NonMvbaClientsAreDisplayedOnEachCaseInSetting : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_that_has_non_mvba_clients()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd").Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NewIntervenor().AsNonMvbaClient().Save()
					.ReturnToCase()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.UiState(
						x =>
						{
							var listItemWrapper = x.ListWithId("lstActiveSettingCases").Rows().First();
							listItemWrapper.Element.FindElement(By.ClassName("nonmvbaclients")).Text.Contains("Intervenor").ShouldBeTrue();
						});
			}
		}

		[TestFixture]
		public class CitationByPostingOrPublicationShouldBeDisplayedOnEachCaseInSetting : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_that_has_citation_by_posting__Should_indicate_that_the_case_has_a_citation_by_posting_on_the_setting_page()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant()
					.FillMinimalFields()
					.UiState(
						x => x.DropDownListWithLabel("Capacity:").SetTo("lienholder"),
						x => x.DropDownListWithLabel("Service Type:").SetTo("citationByPosting")
					)
					.Save()
					.BackToCase()
					.AddToActiveWorkingSet()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.CitationByPosting)
					.Continue()
					.Generate()
					.ReturnToCase()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.UiState(
						x =>
						{
							var listItemWrapper = x.ListWithId("lstActiveSettingCases").Rows().First();
							listItemWrapper.Element.Text.Contains(ServiceType.CitationByPosting.Description).ShouldBeTrue();
						});
			}
		}

		[TestFixture]
		public class ReinstateAWithdrawnCaseInSetting : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_withdrawn_in_setting_should_be_reinstated_in_the_setting()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.NavigateToRemoveFromSettingsPage()
					.SelectAll()
					.WithdrawCasesFromSetting()
					.ReturnToSetting()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.ListWithId("lstActiveSettingCases").Rows().Any().ShouldBeFalse(),
						x => x.SpanWithId("spanWithdrawnCases").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.ListWithId("lstWithdrawnCases").IsVisible().IsTrue, errorMessage:"wait for withdrawn cases to be visible"),
						x => x.ListWithId("lstWithdrawnCases").Rows().Any().ShouldBeTrue()
					)
					.NavigateToReinstateCasesPage()
					.SelectAll()
					.ReinstateCases()
					.ReturnToSetting()
					.UiState(
						x => x.ListWithId("lstActiveSettingCases").Rows().Any().ShouldBeTrue()
					);
			}
		}

		[TestFixture]
		public class RemoveCaseFromSetting : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_the_case_in_setting_is_removed_should_be_able_to_delete_the_case_from_the_setting()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"),
						x => x.InputWithLabel("Court Type:").SetTo("District Court"),
						x => x.InputWithLabel("Court Number:").SetTo("3rd"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.NavigateToRemoveFromSettingsPage()
					.SelectAll()
					.RemoveCasesFromSetting();
			}
		}

		[TestFixture]
		public class Reorder_setting_cases : BrowserTestBase
		{
			[Test][Retry(2)]
			public void When_setting_cases_are_reordered__the_changes_should_persist()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant()
					.FillMinimalFields()
					.UiState(
						x => x.DropDownListWithLabel("Capacity:").SetTo("lienholder"),
						x => x.DropDownListWithLabel("Service Type:").SetTo("citationByPosting")
					)
					.Save()
					.BackToCase()
					.AddToActiveWorkingSet()
					.Menu().NewSuitCase().AddSuit_click_Create_Case()
					.FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/2/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant()
					.FillMinimalFields()
					.UiState(
						x => x.DropDownListWithLabel("Capacity:").SetTo("lienholder"),
						x => x.DropDownListWithLabel("Service Type:").SetTo("personal")
					)
					.Save()
					.BackToCase()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
                    .SortCases()
					.UiState(x =>
                    {
                        SortSettingWorkingSetCasesWrapper.Controls.Sort(x).Click();
                        x.WaitUntil(y => y.CheckBoxesWithName("cases").Any());
                    })
                    .UiState(x =>
                    {
                        x.WaitForPendingRequests();
                    })
                    .UiState(x =>
					{
						const string listId = "lstCases";
						var listItems = x.ListWithId(listId).Rows().ToList();
						var itemIdsInOrder = listItems.Select(y => y.Element.GetAttribute("data-id")).ToArray();
						var first = listItems.First().Element;
						x.WaitForSpinnerToHide();
						first.FindElement(By.ClassName("move-down")).ClickAndWaitForAngular(x);
						x.WaitForSpinnerToHide();
						x.WaitForPendingRequests();
						x.WaitUntil(y =>
						{
							var itemsAfter = x.ListWithId(listId).Rows().ToList();
							var firstItemAfter = itemsAfter.First().Element.GetAttribute("data-id");
							return firstItemAfter != itemIdsInOrder.First();
						}, errorMessage:"wait for setting cases to change");
						new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000));
						x.RefreshPage();
						x.WaitForSpinnerToHide();
						var itemsAfterRefresh = x.ListWithId(listId).Rows().ToList();
						var firstItemAfterRefresh = itemsAfterRefresh.First().Element.GetAttribute("data-id");
						firstItemAfterRefresh.ShouldBeEqualTo(itemIdsInOrder.Last());
					});
			}
		}

		[TestFixture]
		public class When_asked_to_search_for_a_setting_in_menu_search_box : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_setting_to_search__should_be_able_to_search_the_setting()
			{
				const string settingDate = "6/1/2013";
				const string settingCounty = "Anderson";

				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo(settingDate),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo(settingCounty),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd").Save_Setting()
					.Menu()
					.SearchSettings($"{settingCounty.ToLower()} 2013 June")
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.is_on_page_with_title("Settings"),
						x => x.TableWithId("lstWorkOrders").Rows().Count().ShouldBeEqualTo(1)
//						x => x.InputWithLabel("Setting Date:").ShouldBeEqualTo(settingDate),
//						x => x.DropDownListWithId("county").GetSelectedText().ShouldBeEqualTo(settingCounty)
					);
			}
		}


		[TestFixture]
		public class When_asked_to_create_setting_with_other_location : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_setting_with_other_location__should_be_able_to_load_the_setting_page()
			{
				const string settingDate = "6/1/2013";
				const string settingCounty = "Anderson";

				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo(settingDate),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo(settingCounty),
						x => x.InputWithLabel("Setting Location:").SetTo("Other Location"),
						x => x.InputWithLabel("Other Location:").SetTo("Other Location"))
					.Save_Setting()
					.Menu()
					.SearchSettings($"{settingCounty.ToLower()} 2013 June")
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.is_on_page_with_title("Settings"),
						x => x.TableWithId("lstWorkOrders").Rows().Count().ShouldBeEqualTo(1)
					)
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.UiState(x => x.InputWithLabel("Other Location:").ShouldBeEqualTo("Other Location"));
			}
		}
	}
}