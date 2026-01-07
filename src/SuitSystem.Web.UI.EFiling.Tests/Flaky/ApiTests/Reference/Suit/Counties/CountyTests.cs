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

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Reference.Suit.Counties
{
	[UsedImplicitly]
	public class CountyTests
	{
		[TestFixture]
		public class WhenAskedToSetUpDataEFileTexasConfiguration : BaseConfigurationTest
		{
			public const string CountyName = "Anderson";

            [Test][Retry(2)]
            [Ignore("make nunit happy")]
            public void Should_be_able_to_configure_the_courts_settings_for_counties_with_multiple_courts()
			{
				const string countyName = "Anderson";
				const string stateCourt = "87th Judicial District";
				const string stateCourt2 = "349th Judicial District";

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
					.OnHomePage().Menu().Reference().Counties()
					.EditCountyWithName(countyName)
					.OpenCaseConfiguration()
					.EnableEfiling(true)
					.SetUpCaseConfiguration(EFileTexasSettingConstants.CountyCourt)
					.SetUpSuitCaseType()
					.SetUpTaxWarrantCaseType()
					.SaveCaseConfiguration()
					.CloseCaseConfiguration()
					.ReturnToCountyList();

				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.EditStateCourtWithName(stateCourt)
					.EditCountyWithName(countyName)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration("Anderson County - 87th District Court")
					.SaveCaseConfiguration()
					.CloseCaseConfiguration()
					.ReturnToStateCourtList();

				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.EditStateCourtWithName(stateCourt2)
					.EditCountyWithName(countyName)
					.OpenCaseConfiguration()
					.SetUpCaseConfiguration("Anderson County - 349th District Court")
					.SaveCaseConfiguration()
					.CloseCaseConfiguration()
					.ReturnToStateCourtList();

				Start
					.OnHomePage().Menu().Reference().Counties()
					.EditCountyWithName(countyName)
					.ConfigureCourts()
					.OpenCaseConfiguration()
					.SetUpSuitCaseType()
					.SetUpTaxWarrantCaseType()
					.SaveCourtsConfiguration()
					.CloseCaseConfiguration()
					.OpenPartyConfiguration()
					.SetUpSuitPartyTypes()
					.SetUpTaxWarrantPartyTypes()
					.ClosePartyConfiguration()
					.OpenFilingCodeConfiguration()
					.SetUpSuitFilingCodes()
					.SetUpTaxWarrantFilingCodes()
					.CloseFilingCodeConfiguration()
					.UiState(x => x.NavigationControlWithText("Return to " + countyName + " County"))
					.ReturnToCountyList();

				Start
					.OnHomePage().Menu().Reference().StateCourts()
					.EditStateCourtWithName(stateCourt2)
					.EditCountyWithName(countyName)
					.OpenCaseConfiguration()
					.UiState(x =>
					{
						x.DropDownListWithId("suitCaseTypeCode").GetSelectedText().ShouldBeEqualTo("Tax Delinquency");
						x.DropDownListWithId("taxWarrantCaseTypeCode").GetSelectedText().ShouldBeEqualTo("Other Tax");
					})
					.CloseCaseConfiguration();
			}
		}
	}
}