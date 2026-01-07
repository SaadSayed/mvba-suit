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

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Suit.Plaintiff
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
        public void Given_a_plaintiff_attorney_is_added_from_eFileTexas_lookup__Should_be_able_to_clear_the__eFiling_Service_Contact__field()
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
                    x => x.TextBoxWithId("eFileTexasServiceContactEmail").Text().ShouldNotBeEqualTo("")
                )
                .ClearServiceContact()
                .UiState(
                    x => x.TextBoxWithLabel("eFiling Service Contact:").ShouldBeEqualTo("")
                )
                .Update();
        }

    }
}