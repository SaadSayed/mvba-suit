using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Bankruptcy.Claimant
{
	[UsedImplicitly]
	public class BankruptcyClaimantTests
	{
		[TestFixture]
		public class When_a_claimant_is_edited : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Given_two_tracts_with_the_same_claimant_have_estimated_taxes_for_the_same_year__Should_only_show_that_year_once_on_the_claimant_edit_page()
			{
				var bankruptcyCaseDetailPageWrapper = Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.SelectDistrict("Western")
					.SelectDivision("Waco")
					.Save()
					.ReturnToBankruptcyCaseDetails();

				var estimatedTaxYear = 2014;
				var taxRecordsPage = bankruptcyCaseDetailPageWrapper
					.NewTract()
					.FillMinimalFields()
					.Save()
					.AddNew_PropertyAccount()
					.AddFromEnterpriseSearch()
					.UiState("select a county and enter name",
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("John")
					)
					.SearchWithSingleSelect()
					.UiState("select a property account",
						x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
					)
					.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
					.Save()
					;

				{
					for (var i = 5; i > 0; i--)
					{
						taxRecordsPage
							.AddEstimatedTaxRecords(estimatedTaxYear - i);
					}

					taxRecordsPage
						.AddEstimatedTaxRecords(estimatedTaxYear);
				}

				taxRecordsPage
					.Save()
					.ReturnToBankruptcyCase();

				estimatedTaxYear = 2013;
				taxRecordsPage = bankruptcyCaseDetailPageWrapper
					.NewTract()
					.FillMinimalFields()
					.Save()
					.AddNew_PropertyAccount()
					.AddFromEnterpriseSearch()
					.WithCounty("Bosque County")
					.WithName("John")
					.SearchWithSingleSelect()
					.UiState("pick first search result",
						x =>
						{
							var radioOptionWrapper = x.RadioOptionsWithName("accounts").First();
							radioOptionWrapper.ClickAndWaitForAngular(); // pick the first one but
							radioOptionWrapper.Element.SendKeys(Keys.ArrowDown); // have to down arrow to get to 2nd result b/c can't scroll the div
						})
					.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
					.Save()
					;

				{
					for (var i = 5; i > 0; i--)
					{
						taxRecordsPage
							.AddEstimatedTaxRecords(estimatedTaxYear - i);
					}
					taxRecordsPage
						.AddEstimatedTaxRecords(estimatedTaxYear);
				}

				taxRecordsPage
					.Save()
					.ReturnToBankruptcyCase()
					.AddClaimant()
					.ListJurisdictionsBasedOnPropertyAccountAndCaseDebtorCounty()
					.Save()
					.SelectDocuments()
					.Claims()
					.Select(DocumentType.NoticeOfAppearance)
					.Continue()
					.SelectPotentialClaimants()
                    .SelectSigningAttorney()
					.Generate()
					.SelectDocuments()
					.ClientLetters()
					.Select(DocumentType.DropBalanceLetter)
					.Continue()
					.SelectClaimants()
                    .SelectSigningAttorney()
                    .Generate()
					.ReturnToCase()
					.EditFirstClaimant();
			}
		}
	}
}