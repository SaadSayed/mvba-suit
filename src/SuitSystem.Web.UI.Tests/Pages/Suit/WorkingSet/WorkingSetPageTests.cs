using System;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.WorkingSet
{
	[UsedImplicitly]
	public class WorkingSetPageTests
	{
		[TestFixture]
		public class Reorder_working_set_cases : BrowserTestBase
		{
			[Test][Retry(2)]
			public void When_working_set_cases_are_reordered__the_changes_should_persist()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("normal")
					)
					.Save()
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
					.EditFirstAsNormalWorkingSet()
                    .Sort()
					.UiState(x =>
						{
                            WorkingSetNormalTypeSortPageWrapper.Controls.Sort(x).Click();
						})
					.MoveLastItemToTheTop();
			}
		}

		[TestFixture]
		public class When_asked_to_create_a_normal_working_set : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_the__working_set_type_as_normal_and_name__Should_create_a_normal_working_set()
			{
				Start.OnMyWorkingSetsPage()
					.CreateNewWorkingSet()
					.SetName("normal_ws")
					.SetType(WorkingSetType.Normal)
					.Save()
					.UiState(
						x => x.get_success_message_angular("Working Set was successfully saved.")
					);
			}
		}
	}
}