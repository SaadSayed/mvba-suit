using System;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Plaintiff
{
	[TestFixture]
	public class PlaintiffNewPageTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Should_be_able_to_create_MvbaClient_Plaintiff()
		{
			Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewPlaintiff()
				.UiState(
					x => x.Set("Client:").SelectAnyOptionExcept(ClientType.NonMvbaClient.Description),
					x => x.WaitUntil(y =>
						{
							var selectedText = y.DropDownListWithId("client").GetSelectedText();
							return selectedText != ClientType.NonMvbaClient.Description;
						},
						errorMessage:"wait for search results")
				)
				.Save();
		}

		[Test][Retry(2)]
		public void Should_be_able_to_create_NonMvbaClient_Plaintiff()
		{
			Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewPlaintiff()
				.UiState(
					x => x.Set("Client:").SetTo(ClientType.NonMvbaClient.Description),
					x => x.Set("Name:").SetTo("Bob P " + DateTime.Today.DayOfWeek)
				)
				.Save();
		}

		[Test][Retry(2)]
		public void Given_a_plaintiff_attorney_is_added_from_iMPACT_lookup__Should_not_change_the_value_of_the_hidden__id__field()
		{
			string id = null;
			const string barNumber = "abc123a4";
			Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewPlaintiff()
				.UiState(
					x => x.Set("Client:").SetTo(ClientType.NonMvbaClient.Description),
					x => x.Set("Name:").SetTo("Bob P " + DateTime.Today.DayOfWeek),
					x => x.TextBoxWithId("attorney_name").SetTo("Thomas Edison"),
					x => x.Set("Bar Number:").SetTo(barNumber)
				)
				.Save()
				.UiState("checking field values after 1st save",
					x => id = x.GetHiddenDataValueWithId("id"),
					x => id.ShouldNotBeNullOrEmpty("hidden id is unexpectedly null or empty"),
					x => x.TextBoxWithId("attorney_name").ShouldBeEqualTo("Thomas Edison"),
					x => x.TextBoxWithLabel("Bar Number:").ShouldBeEqualTo(barNumber)
				)
				.AddNew()
				.UiState(
					x => x.Set("Client:").SetTo(ClientType.NonMvbaClient.Description),
					x => x.Set("Name:").SetTo("Bob Q " + DateTime.Today.DayOfWeek),
					x => x.TextBoxWithId("attorney_name").SetTo("Thomas Edison")
				)
				.SearchImpact()
				.UiState(
					x => x.RadioOptionWithId("attorney_0").SelectIt()
				)
				.Add_and_return_to_Edit_Plaintiff_page()
				.UiState("check bar number",
					x => x.TextBoxWithLabel("Bar Number:").ShouldHaveTextValue(barNumber)
				)
				.Save();
		}
	}
}