using System;

using FluentBrowserAutomation;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Suits.Answer;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Suit.Plaintiff
{
    [TestFixture]
    public class PlaintiffNewPageTests : BaseBrowserTestWithCanChangeLookupDataPermission
    {
	    protected override void BeforeEachTest()
	    {
		    base.BeforeEachTest();
		    var mediator = IoCUtility.GetInstance<IMediator>();
		    var jurisdiction = mediator.GetJurisdiction("L011"); // bastrop
            JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 7);
	    }

	    private const string CountyName = "Bastrop";

        [Test][Retry(2)]
        public void Should_populate_the_attorney_fields_from_Answer_and_ServiceContact_searches()
        {
            if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
            {
                return;
            }
            SuitPlaintiffEditPageWrapper.CreateCachedAttorneyServiceResult(new ServiceContact{LastName = "Bragg", Email = "bragg@mvbalaw.com"});

			const string barNumber = "21231231";

			WithIsAdminPermission();

			Start.OnHomePage()
				.Menu().Reference().Counties()
				.EditCountyWithName(CountyName)
				.OpenCaseConfiguration()
				.EnableEfiling(true)
				.EnableEfilingLink(true)
				.SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2)
				.Menu()
				.ReturnToHomePage()
				.Menu()
				.NewSuitCase()
				.AddSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty(CountyName)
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
					}, errorMessage: "choose Disclaimer, wait for defendants to show"),
					x => AnswerNewPageWrapper.Controls.Name(x).SetTo("John Smith"),
					x => AnswerNewPageWrapper.Controls.BarNumber(x).SetTo(barNumber),
					x => AnswerNewPageWrapper.Controls.FirmName(x).SetTo("John Smith LLC"),
					x => AnswerNewPageWrapper.Controls.CareOf(x).SetTo("Mary"),
					x => AnswerNewPageWrapper.Controls.Street(x).SetTo("700 Jeffrey Way"),
					x => AnswerNewPageWrapper.Controls.City(x).SetTo("Round Rock"),
					x => AnswerNewPageWrapper.Controls.State(x).SetTo("Texas"),
					x => AnswerNewPageWrapper.Controls.ZipCode(x).SetTo("78665"),
					x => AnswerNewPageWrapper.Controls.Phone(x).SetTo(" 5125551212"),
					x => AnswerNewPageWrapper.Controls.PhoneExtension(x).SetTo("1231"),
					x => AnswerNewPageWrapper.Controls.Fax(x).SetTo(" 5125552121"),
					x => AnswerNewPageWrapper.Controls.FaxExtension(x).SetTo("3212"),
					x => AnswerNewPageWrapper.Controls.Email(x).SetTo("js@johnsmithllc.com")
				)
				.select_a_defendant()
				.Save()
				.BackToCase()
				.NewPlaintiff()
				.UiState(
					x => x.InputWithId("attorney_name").SetTo("John")
				)
				.SearchImpact()
				.UiState(
					x => x.RadioOptionWithId("attorney_0").SelectIt()
				)
				.Add_and_return_to_Edit_Plaintiff_page()
				.UiState("checking populated data",
					x => x.InputWithId("attorney_name").ShouldBeEqualTo("John Smith"),
					x => x.InputWithLabel("Bar Number:").ShouldBeEqualTo(barNumber),
					x => x.InputWithLabel("Firm Name:").ShouldBeEqualTo("John Smith LLC"),
					x => x.InputWithLabel("Care of:").ShouldBeEqualTo("Mary"),
					x => x.InputWithLabel("Street:").ShouldBeEqualTo("700 Jeffrey Way"),
					x => x.InputWithLabel("City:").ShouldBeEqualTo("Round Rock"),
					x => x.InputWithLabel("State:").SelectedOptionShouldBeEqualTo("Texas"),
					x => x.InputWithLabel("Phone:").ShouldBeEqualTo("(512) 555-1212"),
					x => x.InputWithId("attorney_phone_extension").ShouldBeEqualTo("1231"),
					x => x.InputWithLabel("Fax:").ShouldBeEqualTo("(512) 555-2121"),
					x => x.InputWithId("attorney_fax_extension").ShouldBeEqualTo("3212"),
					x => x.InputWithLabel("Email:").ShouldBeEqualTo("js@johnsmithllc.com")
				)
				.UiState(
					x => x.InputWithId("attorney_name").SetTo("Bragg"),
					x => x.InputWithId("attorney_firmName").SetTo(" ")
				)
				.SearchServiceContacts()
				.UiState(
					x => x.RadioOptionWithId("serviceContactSearchResultId_0").SelectIt()
				)
				.Add_and_return_to_Edit_Plaintiff_page()
				.UiState(
					x => x.WaitUntil(y => y.TextBoxWithId("eFileTexasServiceContactEmail").Text() != "", errorMessage: "wait for selected service contact data to populate"),
					x => x.TextBoxWithId("eFileTexasServiceContactEmail").Text().ShouldNotBeEqualTo("")
				);
		}


        [Test][Retry(2)]
        public void Given_a_plaintiff_attorney_is_added_from_eFileTexas_lookup__Should_populate_the_GUID()
        {
            if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
            {
                return;
            }
            SuitPlaintiffEditPageWrapper.CreateCachedAttorneyServiceResult(new ServiceContact{LastName = "Johnson", Email = "johnson@mvbalaw.com"});

			const string barNumber = "abc123a";
            Start.OnHomePage().Menu().Reference().Counties()
                .EditCountyWithName(CountyName)
                .OpenCaseConfiguration()
                .EnableEfilingLink(true)
                .SetUpEFileTexasConfiguration(EFileTexasSettingConstants.CountyCourt, EFileTexasSettingConstants.SuitCaseType2);

            Start.WithANewSuit_click_Create_Case().FillMinimalFieldsWithCounty("Bastrop").Save()
	            .ReturnToCaseDetail()
				.NewPlaintiff()
                .UiState(
                    x => x.Set("Client:").SetTo(ClientType.NonMvbaClient.Description),
                    x => x.Set("Name:").SetTo("Bob P " + DateTime.Today.DayOfWeek),
                    x => x.TextBoxWithId("attorney_name").SetTo("Thomas"),
                    x => x.Set("Bar Number:").SetTo(barNumber)
                )
                .Save()
                .AddNew()
                .UiState(
                    x => x.Set("Client:").SetTo(ClientType.NonMvbaClient.Description),
                    x => x.Set("Name:").SetTo("Bob Q " + DateTime.Today.DayOfWeek)
                )
                .Save()
                .UiState(
                    x => x.TextBoxWithId("attorney_name").SetTo("johnson")
                )
                .SearchServiceContacts()
                .UiState(
                    x => x.RadioOptionWithId("serviceContactSearchResultId_0").SelectIt()
                )
                .Add_and_return_to_Edit_Plaintiff_page()
                .UiState(
					x => x.WaitUntil(y => y.TextBoxWithId("eFileTexasServiceContactEmail").Text() != "", errorMessage: "wait for selected service contact data to populate"),
                    x => x.TextBoxWithLabel("eFiling Service Contact:").ShouldNotHaveTextValue("")
                )
                .Save();
        }
    }
}