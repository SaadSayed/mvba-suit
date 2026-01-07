using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.EFiling.Tests.Wrappers.Extensions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Reference.Suit.StateCourts
{
	[UsedImplicitly]
	public class StateCourtTests
	{
		[TestFixture]
		public class WhenAskedToSetUpDataEFileTexasConfiguration : BaseConfigurationTest
		{
            public const string County2Name = "Gregg";
			private const string CountyName = "Anderson";
			private const string StateCourt2Name = "County Court At Law No. 2";
			private const string StateCourtName = "3rd Judicial District";

			[Test][Retry(2)]
			public void Given_configured__should_paste_default_values_when_case_configuration_paste_button_is_clicked()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }
                Start
					.OnHomePage().Menu().Reference().StateCourts()
					.EditStateCourtWithName(StateCourtName)
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration(EFileTexasSettingConstants.StateCourt)
					.SetUpSuitCaseType()
					.SaveCaseConfiguration()
					.CopyCaseConfiguration()
					.SetUpCaseConfiguration("Williamson County - District Clerk", null, "Civil - Tax")
					.PasteCaseConfiguration()
					.UiState(
						x => x.WaitUntil(y=>y.DropDownListWithLabel("Court:").OptionWithText(EFileTexasSettingConstants.StateCourt).Element.Selected),
						x => x.DropDownListWithLabel("Court:").SelectedOptionShouldBeEqualTo(EFileTexasSettingConstants.StateCourt)
					);
			}

			[Test][Retry(2)]
            public void Given_configured__should_paste_default_values_when_filing_code_configuration_paste_button_is_clicked()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }
                Start
					.OnHomePage().Menu().Reference().LegalDocuments()
					.Edit(DocumentType.Citation.Description)
					.UiState(
						x => x.CheckBoxWithLabel("Tax Warrant").CheckIt(),
						x => x.RadioOptionWithId("filingTypeBoth").SelectIt()
					)
					.Save();

				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.EditStateCourtWithName(StateCourtName)
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration(EFileTexasSettingConstants.StateCourt)
					.SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
					.SaveCaseConfiguration()
					.OpenFilingCodeConfiguration()
					.SetUpSuitFilingCodes()
					.CopyFilingCodeConfiguration()
					.ScrollToStateCourtListLink()
					.ReturnToStateCourtList()
					.EditStateCourtWithName(StateCourt2Name)
					.EditCountyWithName(County2Name)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration(EFileTexasSettingConstants.StateCourt)
					.SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
					.SaveCaseConfiguration()
					.CloseCaseConfiguration()
					.OpenFilingCodeConfiguration()
					.PasteFilingCodeConfiguration()
					.CloseFilingCodeConfiguration()
					.OpenFilingCodeConfiguration()
					.UiState(x =>
					{
						var dropDownListWithId = x.DropDownListWithId("suitintervention_" + DocumentType.Citation.Key);
						x.WaitForSpinnerToHide();
						x.WaitForPendingRequests(1000);
						new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5000));
						List<Tuple<string, bool>> optionWrappers = null;
						x.WaitUntil(z =>
						{
							try
							{
								optionWrappers = dropDownListWithId.Options.Select(y => new Tuple<string, bool>(y.Text, y.Element?.Selected ?? false)).ToList();
								return true;
							}
							catch (NullReferenceException)
							{
								return false;
							}
						});
						var single = optionWrappers.Single(y=>y.Item2);
						single.Item1.ShouldBeEqualTo(EFileTexasSettingConstants.DocumentNameAmendedFiling);
					});
			}

			[Test][Retry(2)]
            public void Given_configured__should_paste_default_values_when_party_configuration_paste_button_is_clicked()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }
                Start
					.OnHomePage().Menu().Reference().StateCourts()
					.EditStateCourtWithName(StateCourtName)
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration(EFileTexasSettingConstants.StateCourt)
					.SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
					.SaveCaseConfiguration()
					.OpenPartyConfiguration()
					.SetUpSuitPartyTypes()
					.CopyPartyConfiguration()
					.ScrollToStateCourtListLink()
					.ReturnToStateCourtList()
					.EditStateCourtWithName(StateCourt2Name)
					.EditCountyWithName(County2Name)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration(EFileTexasSettingConstants.StateCourt)
					.SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
					.SaveCaseConfiguration()
					.CloseCaseConfiguration()
					.OpenPartyConfiguration()
					.PastePartyConfiguration()
					.UiState(
						x => x.WaitUntil(y => y.DropDownListWithId("suitintervention_plaintiff").Exists().IsTrue),
						x => x.DropDownListWithId("suitintervention_plaintiff").SelectedOptionShouldBeEqualTo(EFileTexasSettingConstants.SuitPartyTypePlaintiff)
					);
			}

			[Test][Retry(2)]
            public void Should_be_able_to_configure_the_eFileTexas_settings()
            {
                if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
                {
                    return;
                }
                Start
					.OnHomePage().Menu().Reference().LegalDocuments()
					.Edit(DocumentType.Citation.Description)
					.UiState(
						x => x.CheckBoxWithLabel("Tax Warrant").CheckIt(),
						x => x.RadioOptionWithId("filingTypeBoth").SelectIt()
					)
					.Save()
					.ReturnToLegalDocumentList()
					.Edit(DocumentType.CertifiedTaxAffidavit.Description)
					.UiState(
						x => x.CheckBoxWithLabel("Tax Warrant").CheckIt(),
						x => x.RadioOptionWithId("filingTypeBoth").SelectIt()
					)
					.Save();

				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.EditStateCourtWithName(StateCourtName)
					.EditCountyWithName(CountyName)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration(EFileTexasSettingConstants.StateCourt)
					.SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
					.SetUpTaxWarrantCaseType()
					.SaveCaseConfiguration()
					.CloseCaseConfiguration()
					.OpenPartyConfiguration()
					.SetUpSuitPartyTypes()
					.SetUpTaxWarrantPartyTypes()
					.ClosePartyConfiguration()
					.OpenFilingCodeConfiguration()
					.SetUpSuitFilingCodes()
					.SetUpTaxWarrantFilingCodes()
					.CloseFilingCodeConfiguration()
					.ScrollToStateCourtListLink()
					.ReturnToStateCourtList();
			}
		}
	}
}