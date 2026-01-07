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

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Answer
{
	[UsedImplicitly]
	public class AnswerEditTests
	{
		[TestFixture]
		public class When_an_answer_is_added_for_2_defendants_at_once : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_only_store_the_answer_once()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.NewDefendant()
					.SetDefendantNameTo("Mary", "Jane", "Thursday")
					.Save()
					.AddAnswer()
					.UiState(
						x => x.WaitUntil(y =>
						{
							AnswerNewPageWrapper.Controls.AnswerType(y).SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage: "choose Disclaimer, wait for defendants to show"),
						x => AnswerNewPageWrapper.Controls.Name(x).SetTo("John Smith"),
						x => AnswerNewPageWrapper.Controls.BarNumber(x).SetTo("1231231"),
						x => AnswerNewPageWrapper.Controls.FirmName(x).SetTo("John Smith LLC"),
						x => AnswerNewPageWrapper.Controls.CareOf(x).SetTo("Mary"),
						x => AnswerNewPageWrapper.Controls.Street(x).SetTo("700 Jeffrey Way"),
						x => AnswerNewPageWrapper.Controls.ZipCode(x).SetTo("78664").Blur(),
						x => x.WaitUntil(y => AnswerNewPageWrapper.Controls.City(y).HasTextValue("Round Rock"), errorMessage: "wait for accumail to populate address"),
						x => AnswerNewPageWrapper.Controls.Phone(x).SetTo(" 5125551212"),
						x => AnswerNewPageWrapper.Controls.PhoneExtension(x).SetTo("1231"),
						x => AnswerNewPageWrapper.Controls.Fax(x).SetTo(" 5125552121"),
						x => AnswerNewPageWrapper.Controls.FaxExtension(x).SetTo("3212"),
						x => AnswerNewPageWrapper.Controls.Email(x).SetTo("js@johnsmithllc.com")
					)
					.Select_defendants(0, 1)
					.Save()
					.UiState(
						x => AnswerEditPageWrapper.Controls.Defendant(x).Click(),
						x => x.WaitForSpinnerToHide()
					)
					.UiState(
						x =>
						{
							x.TextBoxWithId("mailingAddress_zipCode").ScrollToIt();
							x.TableWithId("tblAnswers").Rows().Count().ShouldBeEqualTo(1);
						})
					.UiState(
						x => x.NavigationControlWithId("lnkPrevious").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide()
					)
					.UiState(
						x =>
						{
							x.TextBoxWithId("mailingAddress_zipCode").ScrollToIt();
							x.TableWithId("tblAnswers").Rows().Count().ShouldBeEqualTo(1);
						});
			}
		}

		[TestFixture]
		public class When_an_answer_is_edited_from_the_defendant_page : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_be_able_to_link_it_to_another_defendant()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.BackToCase()
					.NewDefendant()
					.SetDefendantNameTo("John", "H", "Smith", "Jr")
					.Save()
					.AddAnswer()
					.SetAnswerType(AnswerType.Disclaimer)
					.Select_defendants(1)
					.Save()
					.BackToCase()
					.EditDefendant(1)
					.EditARandomAnswer(AnswerType.Disclaimer.Description)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x =>
                        {
                            var defendantCheckBoxes = AnswerEditPageWrapper.Controls.DefendantCheckBoxes(x);
                            defendantCheckBoxes.First().ShouldNotBeChecked();
                            defendantCheckBoxes.Last().ShouldBeChecked();
                        }
					)
					.Select_defendants(0) // link to the other defendant
					.Save()
					.BackToCase()
					.EditDefendant(0)
					.EditARandomAnswer(AnswerType.Disclaimer.Description) // both should still be checked when we return to the page
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x =>
                        {
                            var defendantCheckBoxes = AnswerEditPageWrapper.Controls.DefendantCheckBoxes(x);
                            defendantCheckBoxes.First().ScrollToIt();
                            defendantCheckBoxes.First().ShouldBeChecked();
                            defendantCheckBoxes.Last().ShouldBeChecked();
                        }
					);
			}

			[Test][Retry(2)]
			public void Should_return_to_the_defendant_page_when_cancel_is_clicked()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.BackToCase()
					.AddAnswer()
					.UiState(
						x => x.WaitUntil(y =>
						{
                            AnswerNewPageWrapper.Controls.AnswerType(y).SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage:"choose Disclaimer, wait for defendants to show"),
						x => AnswerNewPageWrapper.Controls.Name(x).SetTo("John Smith"),
						x => AnswerNewPageWrapper.Controls.BarNumber(x).SetTo("1231231"),
						x => AnswerNewPageWrapper.Controls.FirmName(x).SetTo("John Smith LLC"),
						x => AnswerNewPageWrapper.Controls.CareOf(x).SetTo("Mary"),
						x => AnswerNewPageWrapper.Controls.Street(x).SetTo("700 Jeffrey Way"),
						x => AnswerNewPageWrapper.Controls.ZipCode(x).SetTo("78664").Blur(),
						x => x.WaitUntil(y => AnswerNewPageWrapper.Controls.City(y).HasTextValue("Round Rock"), errorMessage:"wait for accumail to populate address"),
						x => AnswerNewPageWrapper.Controls.Phone(x).SetTo(" 5125551212"),
						x => AnswerNewPageWrapper.Controls.PhoneExtension(x).SetTo("1231"),
						x => AnswerNewPageWrapper.Controls.Fax(x).SetTo(" 5125552121"),
						x => AnswerNewPageWrapper.Controls.FaxExtension(x).SetTo("3212"),
						x => AnswerNewPageWrapper.Controls.Email(x).SetTo("js@johnsmithllc.com")
					)
					.select_a_defendant()
					.Save()
					.BackToCase()
					.EditARandomDefendant()
					.EditARandomAnswer(AnswerType.Disclaimer.Description)
					.UiState("make a change to trigger button state change",
						x => AnswerEditPageWrapper.Controls.Name(x).SetTo("Bob")
					)
					.Cancel_ReturnToDefendantEditPage();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_go_to_a_linked_defendant_page_by_clicking_the_defendant_name_link()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.SetDefendantNameTo("Bob", null, "Grond")
					.Save()
					.BackToCase()
					.AddAnswer()
					.UiState(
						x => x.WaitUntil(y =>
						{
                            AnswerNewPageWrapper.Controls.AnswerType(y).SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage: "choose Disclaimer, wait for defendants to show"),
						x => AnswerNewPageWrapper.Controls.Name(x).SetTo("John Smith"),
						x => AnswerNewPageWrapper.Controls.BarNumber(x).SetTo("1231231"),
						x => AnswerNewPageWrapper.Controls.FirmName(x).SetTo("John Smith LLC"),
						x => AnswerNewPageWrapper.Controls.CareOf(x).SetTo("Mary"),
						x => AnswerNewPageWrapper.Controls.Street(x).SetTo("700 Jeffrey Way"),
						x => AnswerNewPageWrapper.Controls.ZipCode(x).SetTo("78664").Blur(),
						x => x.WaitUntil(y => AnswerNewPageWrapper.Controls.City(y).HasTextValue("Round Rock"), errorMessage: "wait for accumail to populate address"),
						x => AnswerNewPageWrapper.Controls.Phone(x).SetTo(" 5125551212"),
						x => AnswerNewPageWrapper.Controls.PhoneExtension(x).SetTo("1231"),
						x => AnswerNewPageWrapper.Controls.Fax(x).SetTo(" 5125552121"),
						x => AnswerNewPageWrapper.Controls.FaxExtension(x).SetTo("3212"),
						x => AnswerNewPageWrapper.Controls.Email(x).SetTo("js@johnsmithllc.com")
					)
					.select_a_defendant()
					.Save()
                    .Go_to_defendant("Bob Grond (Personal Service)")
					.UiState(
						x => SuitDefendantEditPageWrapper.Controls.DefendantType(x).ShouldBeVisible()
					);

			}
		}

		[TestFixture]
		public class When_an_attorney_is_added_from_search_results : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_populate_the_attorney_fields()
			{
				string id = null;
				const string barNumber = "21231231";
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.BackToCase()
					.AddAnswer()
					.UiState(
						x => x.WaitUntil(y =>
						{
                            AnswerNewPageWrapper.Controls.AnswerType(y).SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage:"choose Disclaimer, wait for defendants to show"),
						x => AnswerNewPageWrapper.Controls.Name(x).SetTo("John Smith"),
						x => AnswerNewPageWrapper.Controls.BarNumber(x).SetTo(barNumber),
						x => AnswerNewPageWrapper.Controls.FirmName(x).SetTo("John Smith LLC"),
						x => AnswerNewPageWrapper.Controls.CareOf(x).SetTo("Mary"),
						x => AnswerNewPageWrapper.Controls.Street(x).SetTo("700 Jeffrey Way"),
						x => AnswerNewPageWrapper.Controls.ZipCode(x).SetTo("78664").Blur(),
						x => x.WaitUntil(y => AnswerNewPageWrapper.Controls.City(y).HasTextValue("Round Rock"), errorMessage:"wait for accumail to populate address"),
						x => x.WaitUntil(y => AnswerNewPageWrapper.Controls.ZipPlus(y).HasTextValue("2413"), errorMessage: "wait for accumail to populate address"),
						x => AnswerNewPageWrapper.Controls.Phone(x).SetTo(" 5125551212"),
						x => AnswerNewPageWrapper.Controls.PhoneExtension(x).SetTo("1231"),
						x => AnswerNewPageWrapper.Controls.Fax(x).SetTo(" 5125552121"),
						x => AnswerNewPageWrapper.Controls.FaxExtension(x).SetTo("3212"),
						x => AnswerNewPageWrapper.Controls.Email(x).SetTo("js@johnsmithllc.com")
					)
					.select_a_defendant()
					.Save()
					.UiState("check values after save",
						x => AnswerEditPageWrapper.Controls.Name(x).ShouldBeEqualTo("John Smith")
					)
					.AddNew()
					.UiState(
						x => x.WaitUntil(y =>
						{
                            AnswerNewPageWrapper.Controls.AnswerType(y).SetTo("Disclaimer");
							return x.InputWithId("answerDefendantIds_0").IsVisible().IsTrue;
						}, errorMessage:"choose Disclaimer again, wait for defendants to show")
					)
					.select_a_defendant()
					.Save()
					.UiState(
						x => id = AnswerEditPageWrapper.Controls.Id(x),
						x => id.ShouldNotBeNullOrEmpty("hidden id is unexpectedly null or empty"),
						x => AnswerEditPageWrapper.Controls.Name(x).SetTo("John")
					)
					.SearchImpact()
					.UiState(
						x => x.RadioOptionWithId("attorney_0").SelectIt())
					.Add_and_return_to_Edit_Answer_page()
					.UiState("checking populated data",
						x => AnswerEditPageWrapper.Controls.Name(x).ShouldBeEqualTo("John Smith"),
						x => AnswerEditPageWrapper.Controls.BarNumber(x).ShouldBeEqualTo(barNumber),
						x => AnswerEditPageWrapper.Controls.FirmName(x).ShouldBeEqualTo("John Smith LLC"),
						x => AnswerEditPageWrapper.Controls.CareOf(x).ShouldBeEqualTo("Mary"),
						x => AnswerEditPageWrapper.Controls.Street(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AnswerEditPageWrapper.Controls.City(x).ShouldBeEqualTo("Round Rock"),
						x => AnswerEditPageWrapper.Controls.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AnswerEditPageWrapper.Controls.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AnswerEditPageWrapper.Controls.ZipPlus(x).ShouldBeEqualTo("2413"),
						x => AnswerEditPageWrapper.Controls.Phone(x).ShouldBeEqualTo("(512) 555-1212"),
						x => AnswerEditPageWrapper.Controls.PhoneExtension(x).ShouldBeEqualTo("1231"),
						x => AnswerEditPageWrapper.Controls.Fax(x).ShouldBeEqualTo("(512) 555-2121"),
						x => AnswerEditPageWrapper.Controls.FaxExtension(x).ShouldBeEqualTo("3212"),
						x => AnswerEditPageWrapper.Controls.Email(x).ShouldBeEqualTo("js@johnsmithllc.com"),
						x => AnswerEditPageWrapper.Controls.Id(x).ShouldBeEqualTo(id)
					)
					.Save();
			}
		}

		[TestFixture]
		public class When_an_waiver_of_service_answer_is_added : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_be_able_to_add_waiver_of_service_without_attorney()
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
					.CreateNewCase_click_Add()
					.FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.FillMinimalFields()
					.Save()
					.BackToCase()
					.NewDefendant()
					.SetDefendantNameTo("John", "H", "Smith", "Jr")
					.Save()
					.AddAnswer()
					.SetAnswerType(AnswerType.WaiverOfService)
					.Select_defendants(1)
					.Save()
					.BackToCase()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting();
			}
		}
	}
}