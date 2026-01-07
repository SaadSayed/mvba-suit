using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Pages.Search
{
	[UsedImplicitly]
	public class AddBankruptcyToCaseTests : BaseBrowserTestWithCanChangeBankruptciesPermission
	{
		[TestFixture]
		public class When_a_bankruptcy_is_added_to_a_case : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_bankruptcy_is_added_to_a_case__Should_return__a_success_message_and_add_bankruptcy_number_on_case_details_page()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState("enter pacer data",
						x => x.TextBoxWithId("pacerSummary").KeyboardSelectAll().KeyboardCopy()
					).SaveWithPacerData();

				var repository = IoCUtility.GetInstance<IRepository>();
				var debtor = repository.GetAll<Participant>().First(x => x.ParticipantType == BankruptcyParticipantType.Debtor);

				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState("fill debtor name",
						x => x.InputWithLabel("Name:").SetTo(debtor.Name).Blur(),
						x => x.WaitUntil(y => ((string)y.InputWithLabel("Last:").Text() ?? "") != "", errorMessage: "wait for last name field to be populated")
					)
					.Save()
					.BackToCase()
					.OpenSearchBankruptcies()
					.Search()
					.UiState(x => x.WaitForSpinnerToHide())
					.UiState("add search result to case",
						x => x.CheckBoxesWithName("bankruptcies").First().ClickAndWaitForAngular(),
						x => BankruptcySearchModalWrapper.Controls.AddBankruptcies(x).Click(),
						x => x.WaitUntil(y => y.SpanWithId("displayHasBankruptcy").IsVisible().IsTrue, errorMessage: "wait for bankruptcy to be visible", secondsToWait:30),
						x => x.get_success_message_angular(AddBankruptciesToSuitCaseAngular.AddedBankruptcyToTheCaseSuccessMessage),
						x =>
                        {
                            var linksWithClassName = x.LinksWithClassName("bankruptcy-links").Where(y=>y.IsVisible().IsTrue).ToList();
                            linksWithClassName.Count.ShouldBeEqualTo(1);
                        });
			}
		}

		[TestFixture]
		public class When_a_bankruptcy_is_removed_from_a_case : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_bankruptcy_is_removed_from_a_case__Should_return__a_success_message_and_remove_bankruptcy_number_from_case_details_page()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState("copy pacer data",
						x => x.TextBoxWithId("pacerSummary").KeyboardSelectAll().KeyboardCopy()
					).SaveWithPacerData();

				var repository = IoCUtility.GetInstance<IRepository>();
				var debtor = repository.GetAll<Participant>().First(x => x.ParticipantType == BankruptcyParticipantType.Debtor);

				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.UiState("enter debtor name and wait for split",
						x => x.InputWithLabel("Name:").SetTo(debtor.Name).Blur(),
						x => x.WaitUntil(y => ((string)y.InputWithLabel("Last:").Text() ?? "") != "", errorMessage: "wait for last name to be populated")
					)
					.Save()
					.BackToCase()
					.OpenSearchBankruptcies()
					.Search()
					.UiState(x => x.WaitForSpinnerToHide())
					.UiState("add search result to case",
						x => x.CheckBoxesWithName("bankruptcies").First().ClickAndWaitForAngular(),
						x => BankruptcySearchModalWrapper.Controls.AddBankruptcies(x).Click(),
						x => x.WaitUntil(y => y.SpanWithId("displayHasBankruptcy").IsVisible().IsTrue, errorMessage: "wait for bankruptcy to be visible", secondsToWait:30),
						x => x.get_success_message_angular(AddBankruptciesToSuitCaseAngular.AddedBankruptcyToTheCaseSuccessMessage),
						x =>
                        {
                            var linksWithClassName = x.LinksWithClassName("bankruptcy-links").Where(y => y.IsVisible().IsTrue).ToList();
                            linksWithClassName.Count.ShouldBeEqualTo(1);
                        })
					.UiState("remove bankruptcy case link",
						x => x.NavigationControlsWithClassName("btnRemoveBankruptcy").First().ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.WaitUntil(y => y.DivWithId("removeBankruptcy").Exists().IsTrue),
						x => x.WaitUntil(y => y.DivWithId("removeBankruptcy").IsVisible().IsTrue),
						x => x.NavigationControlWithId("removeBankruptcy_btnConfirm").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !y.SpanWithId("displayHasBankruptcy").Exists().IsFalse, errorMessage: "wait for bankruptcy to be visible", secondsToWait:30),
						x => x.get_success_message_angular(RemoveBankruptcyFromCaseAngular.RemovedBankruptcyFromTheCaseSuccessMessage),
						x =>
                        {
                            var linksWithClassName = x.LinksWithClassName("bankruptcy-links").Where(y => y.IsVisible().IsTrue).ToList();
                            linksWithClassName.Count.ShouldBeEqualTo(0);
                        });
            }
		}
	}
}