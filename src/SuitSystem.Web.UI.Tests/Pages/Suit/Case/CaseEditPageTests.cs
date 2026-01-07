using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Case
{
	[UsedImplicitly]
	public class CaseEditPageTests
	{
		[TestFixture]
		public class When_DeactivateCheckedTracts_is_clicked : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_deactivate_the_Tract_and_unlink_it_from_the_defendant()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewDefendant().FillMinimalFields().Save()
					.BackToCase()
					.UiState(
						x =>
						{
							var divWrappers = x.DivsWithClassName("list-warning").Select(y => y.Element.Text).ToList();
							divWrappers.Any(y => y.Contains("This defendant has no associated tracts")).ShouldBeFalse();
						}
					)
					.UiState(
						x => x.NavigationControlWithId("lnkReactivateTracts").ShouldNotBeVisible(),
						x => x.NavigationControlWithId("lnkDeactivateTracts").Click(),
						x => x.WaitForSpinnerToHide(),
						x => x.CheckBoxesWithName("tractIds").First().CheckIt()
					)
					.DeactivateCheckedTracts()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							x.NavigationControlWithId("btnReturnToCase").Click();
							x.WaitForSpinnerToHide();
							var divWrappers = x.DivsWithClassName("text-warning").Select(y => y.Element.Text).ToList();
							divWrappers.Any(y => y.Contains("This defendant has no associated tracts")).ShouldBeTrue();
						}
					)
					;
			}
		}

		[TestFixture]
		public class When_DismissCheckedDefendants_is_clicked : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_dismiss_the_Defendant_and_unlink_them_from_the_tract()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewDefendant().FillMinimalFields().Save()
					.BackToCase()
					.UiState(
						x =>
						{
							var divWrappers = x.DivsWithClassName("text-warning").Select(y => y.Element.Text).ToList();
							divWrappers.Any(y => y.Contains("This tract has no associated defendants")).ShouldBeFalse();
						}
					)
					.UiState(
						x => x.NavigationControlWithId("lnkDeactivateDefendants").Click(),
						x => x.WaitForSpinnerToHide(),
						x => x.CheckBoxesWithName("defendantIds").First().CheckIt()
					)
					.DismissCheckedDefendants()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							x.NavigationControlWithId("btnReturnToCase").Click();
							x.WaitForSpinnerToHide();
							var divWrappers = x.DivsWithClassName("text-warning").Select(y => y.Element.Text).ToList();
							divWrappers.Any(y => y.Contains("This tract has no associated defendants")).ShouldBeTrue();
						}
					)
					;
			}
		}

		[TestFixture]
		public class When_unlinking_Bankruptcy_from_Suit : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_an_inactive_suit_linked_to_a_bankruptcy__Should_be_able_to_unlink_the_bankruptcy_from_the_suit()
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
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewDefendant()
					.UiState(x => x.WaitForSpinnerToHide())
					.UiState("enter debtor name and wait for split",
						x => x.InputWithLabel("Name:").SetTo(debtor.Name).Blur(),
						x => x.WaitUntil(y => ((string)y.InputWithLabel("Last:").Text() ?? "") == "White", errorMessage:"wait for last name to be populated"),
						x => x.InputWithLabel("Service Type:").SetTo(ServiceType.PersonalService.Description))
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState("enter debtor address",
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue(""), errorMessage:"focus on care-of, wait for city to populate")
					)
					.Save()
					.BackToCase()
					.OpenSearchBankruptcies()
					.Search()
					.UiState("add search result to case",
						x => x.CheckBoxesWithName("bankruptcies").First().ClickAndWaitForAngular(),
						x => BankruptcySearchModalWrapper.Controls.AddBankruptcies(x).Click(),
						x => x.WaitUntil(y => y.SpanWithId("displayHasBankruptcy").IsVisible().IsTrue, errorMessage:"wait for bankruptcy number to be visible", secondsToWait:30),
						x => x.get_success_message_angular(AddBankruptciesToSuitCaseAngular.AddedBankruptcyToTheCaseSuccessMessage),
						x =>
                        {
                            var linksWithClassName = x.LinksWithClassName("bankruptcy-links").Where(y=>y.IsVisible().IsTrue).ToList();
                            linksWithClassName.Count.ShouldBeEqualTo(1);
                        })
					.ReturnToCase()
					.NewPlaintiff().AsMvbaClient().Save().Save()
					.ReturnToCase()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Citation)
					.Continue()
					.UiState(
						x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
						x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
					)
					.Generate()
					.SelectDocuments()
					.DismissalsAndReleases()
					.Select(DocumentType.DismissalMotionAndOrderCostsPaid)
					.Continue()
					.Generate()
					.ReturnToCase()
					.UiState("bankruptcy case link is visible",
                        x => x.WaitUntil(y => y.ButtonWithId("btnModalRemoveBankruptcy").IsVisible().IsTrue),
                        x => x.ButtonWithId("btnModalRemoveBankruptcy").ShouldBeVisible(),
                        x => x.ButtonWithId("btnModalRemoveBankruptcy").IsEnabled().ShouldBeTrue(),
						x => x.ButtonWithId("btnModalRemoveBankruptcy").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.WaitUntil(y => y.DivWithId("removeBankruptcy").IsVisible().IsTrue),
						x => x.NavigationControlWithId("removeBankruptcy_btnConfirm").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.get_success_message_angular(RemoveBankruptcyFromCaseAngular.RemovedBankruptcyFromTheCaseSuccessMessage),
						x => x.SpanWithId("displayHasBankruptcy").Exists().ShouldBeFalse()
					)
					;
			}
		}
	}
}