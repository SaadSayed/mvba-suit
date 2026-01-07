using System;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Extensions
{
	public static class CountyEditWrapperExtensions
	{
		public static CountyEditPageWrapper CloseCaseConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CloseConfiguration("caseConfiguration_close", "caseConfiguration_save");

			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.SpanWithId("configChangeLabel").IsVisible().IsFalse));
			countyEditPageWrapper.UiState(x => x.get_success_message_angular("County was successfully saved."));
			countyEditPageWrapper.UiState(x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());

			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		private static void CloseConfiguration(this CountyEditPageWrapper countyEditPageWrapper, string buttonToClick, string buttonToCheck)
		{
			countyEditPageWrapper.UiState(x =>
			{
				x.WaitUntil(y =>
				{
					if (x.NavigationControlWithId(buttonToClick).IsVisible().IsTrue && y.NavigationControlWithId(buttonToCheck).IsVisible().IsTrue)
					{
						x.NavigationControlWithId(buttonToClick).ClickAndWaitForAngular();
						x.WaitForSpinnerToHide();
						x.WaitForPendingRequests();
					}
					return x.NavigationControlWithId(buttonToCheck).IsVisible().IsFalse;
				}, errorMessage: "wait for " + buttonToCheck + " to go away after clicking " + buttonToClick);
			});
		}

		public static CountyEditPageWrapper CloseFilingCodeConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CloseConfiguration("filingConfiguration_close", "filingConfiguration_copy");
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper ClosePartyConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CloseConfiguration("partyConfiguration_close", "partyConfiguration_copy");
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper CopyCaseConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CopyPasteConfiguration("caseConfiguration_copy");
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper CopyFilingCodeConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CopyPasteConfiguration("filingConfiguration_copy");
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper CopyPartyConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CopyPasteConfiguration("partyConfiguration_copy");
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		private static void CopyPasteConfiguration(this CountyEditPageWrapper countyEditPageWrapper, string buttonToClick)
		{
			countyEditPageWrapper.UiState(
				x => x.NavigationControlWithId(buttonToClick).ClickAndWaitForAngular(),
				x => x.WaitForPendingRequests(1000)
				);
		}

		public static CountyEditPageWrapper EnableEfiling(this CountyEditPageWrapper countyEditPageWrapper, bool enable)
		{
			countyEditPageWrapper.UiState(x => x.CheckBoxWithId("eFilingEnabled").CheckedState().SetValueTo(enable));
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper EnableEfilingLink(this CountyEditPageWrapper countyEditPageWrapper, bool enable)
		{
			countyEditPageWrapper.UiState(x => x.CheckBoxWithId("eFilingLinkEnabled").CheckedState().SetValueTo(enable));
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper OpenCaseConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.OpenConfiguration("caseConfiguration_edit", "caseConfiguration_save");
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		private static void OpenConfiguration(this CountyEditPageWrapper countyEditPageWrapper, string buttonToClick, string buttonToCheck)
		{
			countyEditPageWrapper.UiState(x =>
			{
				x.NavigationControlWithId(buttonToClick).ClickAndWaitForAngular();
				x.WaitUntil(y => y.NavigationControlWithId(buttonToCheck).Exists().IsTrue);
			});
		}

		public static CountyEditPageWrapper OpenFilingConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.OpenConfiguration("filingConfiguration_edit", "filingConfiguration_copy");
			countyEditPageWrapper.UiState(x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper OpenPartyConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.OpenConfiguration("partyConfiguration_edit", "partyConfiguration_copy");
			countyEditPageWrapper.UiState(x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper PasteCaseConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CopyPasteConfiguration("caseConfiguration_paste");
			countyEditPageWrapper.UiState(x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper PasteFilingCodeConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CopyPasteConfiguration("filingConfiguration_paste");
			countyEditPageWrapper.UiState(x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper PastePartyConfiguration(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.CopyPasteConfiguration("partyConfiguration_paste");
			countyEditPageWrapper.UiState(x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		private static void ResetCaseCategoryIfNeeded(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.UiState(x => x.WaitForPendingRequests(1000));
			var suitCaseTypeCount = 0;
			var taxWarrantTypeCount = 0;
			var remedyCount = 0;
			countyEditPageWrapper.UiState(x =>
			{
				suitCaseTypeCount = x.DropDownListWithId("suitCaseTypeCode").Options.Count();
				taxWarrantTypeCount = x.DropDownListWithId("taxWarrantCaseTypeCode").Options.Count();
				remedyCount = x.DropDownListWithId("remedyCode").Options.Count();
			});
			if (suitCaseTypeCount <= 1 || taxWarrantTypeCount <= 1 || remedyCount <= 1)
			{
				SetCaseCategory(countyEditPageWrapper);
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5000));
			}
		}

		private static void ResetCourtCodeIfNeeded(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.UiState(x => x.WaitForPendingRequests(500));
			var count = 0;
			countyEditPageWrapper.UiState(x => count = x.DropDownListWithId("caseCategoryCode").Options.Count());
			if (count <= 1)
			{
				SetCourtCode(countyEditPageWrapper);
				new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5000));
			}
		}

        public static CountyEditPageWrapper SetUpCaseConfiguration(this CountyEditPageWrapper countyEditPageWrapper, string courtCode, string filerType = null, string caseCategory = null)
		{
			BrowserTestBase.PopulateCodeCache();
			countyEditPageWrapper.CourtCode = courtCode;
			var type = filerType ?? EFileTexasSettingConstants.FilerType;
			countyEditPageWrapper.CaseCategoryCode = caseCategory ?? EFileTexasSettingConstants.CaseCategory;

			SetCourtCode(countyEditPageWrapper);
			countyEditPageWrapper.ResetCourtCodeIfNeeded();
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("filerTypeCode").HasOption(type), 60, "waiting for Filer Type ddl to populate"));
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("filerTypeCode").Select(type),
				x => x.WaitForPendingRequests(5000));
			SetCaseCategory(countyEditPageWrapper);
			countyEditPageWrapper.ResetCaseCategoryIfNeeded();
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("suitCaseTypeCode").Options.Count() > 1, errorMessage: "wait for case type ddl to populate"));
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("suitCaseTypeCode").SelectAnyOptionExcept("Select"),
				x => x.WaitForPendingRequests(5000));
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("remedyCode").Options.Count() > 1, errorMessage: "wait for remedy code ddl to populate"));
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("remedyCode").SelectAnyOptionExcept("Select"),
				x => x.WaitForPendingRequests(5000));

            countyEditPageWrapper.UiState(x => x.DropDownListWithLabel("Payment Account:").SetTo("waiver"));
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		private static void SetCaseCategory(CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("caseCategoryCode").HasOption(countyEditPageWrapper.CaseCategoryCode), 60, "waiting for Case Category ddl to populate"));
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("caseCategoryCode").Select(countyEditPageWrapper.CaseCategoryCode),
				x => x.WaitForPendingRequests(5000));
			new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000));
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("filerTypeCode").Options.Count() > 1, 60, "waiting for Filer Type ddl to populate"));
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("suitCaseTypeCode").Options.Count() > 1, errorMessage: "wait for case type ddl to populate"));
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("remedyCode").Options.Count() > 1, errorMessage: "wait for remedy code ddl to populate"));
		}

		private static void SetCourtCode(CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.UiState(x => x.WaitForPendingRequests(5000));
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => y.DropDownListWithId("courtCode").Options.Any(), 60, "waiting for Court ddl to populate"));
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("courtCode").Select(countyEditPageWrapper.CourtCode),
				x => x.WaitForPendingRequests(5000));
			new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000));
		}

		public static CountyEditPageWrapper SetUpEFileTexasConfiguration(this CountyEditPageWrapper countyEditPageWrapper, string courtCode, string caseType = null)
		{
			BrowserTestBase.PopulateCodeCache();
			countyEditPageWrapper
				.SetUpCaseConfiguration(courtCode ?? EFileTexasSettingConstants.CountyCourt)
				.SetUpSuitCaseType(caseType ?? EFileTexasSettingConstants.SuitCaseType)
				.SetUpTaxWarrantCaseType()
				.SetUpRemedyType()
				.SetUpDamageAmountTypes()
				.SaveCaseConfiguration()
				.CloseCaseConfiguration()
				.OpenPartyConfiguration()
				.SetUpSuitPartyTypes()
				.SetUpTaxWarrantPartyTypes()
				.ClosePartyConfiguration()
				.OpenFilingConfiguration()
				.SetUpSuitFilingCodes()
				.SetUpTaxWarrantFilingCodes()
				.CloseFilingCodeConfiguration();
			return countyEditPageWrapper;
		}

		public static CountyEditPageWrapper SetUpSuitCaseType(this CountyEditPageWrapper countyEditPageWrapper, string suitCaseType = null)
		{
			countyEditPageWrapper.SuitCaseTypeCode = suitCaseType ?? EFileTexasSettingConstants.SuitCaseType;
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("suitCaseTypeCode").Select(countyEditPageWrapper.SuitCaseTypeCode),
				x => x.WaitForPendingRequests(5000));
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper SetUpSuitFilingCodes(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.UiState(
				x =>
				{
					if (x.DropDownListWithId("suitintervention_" + DocumentType.Citation.Description.Replace(" ", "").ToLower()).Exists().IsTrue)
					{
						x.SetDropDownListWithIdTo("suitintervention_" + DocumentType.Citation.Description.Replace(" ", "").ToLower(), EFileTexasSettingConstants.DocumentNameApplication);
						x.SetDropDownListWithIdTo("documentType_suitintervention_" + DocumentType.Citation.Description.Replace(" ", "").ToLower(), EFileTexasSettingConstants.DocumentSecurity);
					}
				}
			);
			countyEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("suitintervention_" + DocumentType.Petition.Description.ToLower(),EFileTexasSettingConstants.DocumentNameApplication),
				x => x.SetDropDownListWithIdTo("documentType_suitintervention_" + DocumentType.Petition.Description.ToLower(), EFileTexasSettingConstants.DocumentSecurity)
				);
			return countyEditPageWrapper;
		}

		public static CountyEditPageWrapper SetUpSuitFilingCodes(this CountyEditPageWrapper countyEditPageWrapper, string documentType, string value, string security)
		{
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("suitintervention_" + documentType.Replace(" ", "").ToLower()).Select(value),
				x => x.DropDownListWithId("documentType_suitintervention_" + documentType.Replace(" ", "").ToLower()).Select(security)
				);
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper SetUpSuitPartyTypes(this CountyEditPageWrapper countyEditPageWrapper, string plaintiff = null, string coplaintiff = null, string intervenor = null, string defendant = null, string noPersonalLiability = null, string purchaser = null, string lienholder = null, string judgmentLienholder = null)
		{
			var suitPartyTypeCoPlaintiff = coplaintiff ?? EFileTexasSettingConstants.SuitPartyTypeCoPlaintiff;
			var suitPartyTypePurchaser = purchaser ?? EFileTexasSettingConstants.SuitPartyTypePurchaser;
			var suitPartyTypeDefendant = defendant ?? EFileTexasSettingConstants.SuitPartyTypeDefendant;
			var suitPartyTypeIntervenor = intervenor ?? EFileTexasSettingConstants.SuitPartyTypeIntervenor;
			var suitPartyTypeLienholder = lienholder ?? EFileTexasSettingConstants.SuitPartyTypeLienholder;
			var suitPartyTypeJudgmentLienholder = judgmentLienholder ?? EFileTexasSettingConstants.SuitPartyTypeJudgmentLienholder;
			var suitPartyTypeNoPersonalLiability = noPersonalLiability ?? EFileTexasSettingConstants.SuitPartyTypeNoPersonalLiability;
			var suitPartyTypePlaintiff = plaintiff ?? EFileTexasSettingConstants.SuitPartyTypePlaintiff;

			countyEditPageWrapper.UiState(
				x => x.WaitUntil(y => y.DropDownListWithId("suitintervention_plaintiff").HasOption(suitPartyTypePlaintiff)),
				x => x.DropDownListWithId("suitintervention_plaintiff").Select(suitPartyTypePlaintiff),
				x => x.DropDownListWithId("suitintervention_coplaintiff").Select(suitPartyTypeCoPlaintiff),
				x => x.DropDownListWithId("suitintervention_intervenor").Select(suitPartyTypeIntervenor),
				x => x.DropDownListWithId("suitintervention_defendant").Select(suitPartyTypeDefendant),
				x => x.DropDownListWithId("suitintervention_nopersonalliability").Select(suitPartyTypeNoPersonalLiability),
				x => x.DropDownListWithId("suitintervention_purchaser").Select(suitPartyTypePurchaser),
				x => x.DropDownListWithId("suitintervention_lienholder").Select(suitPartyTypeLienholder),
				x => x.DropDownListWithId("suitintervention_judgmentlienholder").Select(suitPartyTypeJudgmentLienholder)
				);
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper SetUpTaxWarrantCaseType(this CountyEditPageWrapper countyEditPageWrapper, string taxWarrantCaseType = null)
		{
			countyEditPageWrapper.TaxWarrantCaseTypeCode = taxWarrantCaseType ?? EFileTexasSettingConstants.TaxWarrantCaseType;
			countyEditPageWrapper.WaitForTaxWarrantPartyTypesToPopulate();
			countyEditPageWrapper.UiState(x => x.DropDownListWithId("taxWarrantCaseTypeCode").Select(countyEditPageWrapper.TaxWarrantCaseTypeCode));
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper SetUpTaxWarrantFilingCodes(this CountyEditPageWrapper countyEditPageWrapper)
		{
			var mineralDocument = new string(DocumentType.MineralApplicationForTaxSearchSeizureWarrant.Description.ToLower().Where(char.IsLetter).ToArray());
			var mineralAffidavit = new string(DocumentType.MineralApplicationForTaxSearchSeizureWarrantAffidavit.Description.ToLower().Where(char.IsLetter).ToArray());
			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("taxwarrant_" + mineralDocument).Select(EFileTexasSettingConstants.DocumentNameApplication),
				x => x.DropDownListWithId("documentType_taxwarrant_" + mineralDocument).Select(EFileTexasSettingConstants.DocumentSecurity),
				x => x.DropDownListWithId("taxwarrant_" + mineralAffidavit).Select(EFileTexasSettingConstants.DocumentNameApplication),
				x => x.DropDownListWithId("documentType_taxwarrant_" + mineralAffidavit).Select(EFileTexasSettingConstants.DocumentSecurity)
				);
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		public static CountyEditPageWrapper SetUpTaxWarrantPartyTypes(this CountyEditPageWrapper countyEditPageWrapper, string coplaintiff = null, string defendant = null, string intervenor = null, string lienholder = null, string judgmentLienholder = null, string noPersonalLiability = null, string plaintiff = null, string purchaser = null)
		{
			var taxWarrantPartyTypeCoPlaintiff = coplaintiff ?? EFileTexasSettingConstants.TaxWarrantPartyTypeCoPlaintiff;
			var taxWarrantPartyTypePurchaser = purchaser ?? EFileTexasSettingConstants.TaxWarrantPartyTypePurchaser;
			var taxWarrantPartyTypeDefendant = defendant ?? EFileTexasSettingConstants.TaxWarrantPartyTypeDefendant;
			var taxWarrantPartyTypeIntervenor = intervenor ?? EFileTexasSettingConstants.TaxWarrantPartyTypeIntervenor;
			var taxWarrantPartyTypeLienholder = lienholder ?? EFileTexasSettingConstants.TaxWarrantPartyTypeLienholder;
			var taxWarrantPartyTypeJudgmentLienholder = judgmentLienholder ?? EFileTexasSettingConstants.TaxWarrantPartyTypeJudgmentLienholder;
			var taxWarrantPartyTypeNoPersonalLiability = noPersonalLiability ?? EFileTexasSettingConstants.TaxWarrantPartyTypeNoPersonalLiability;
			var taxWarrantPartyTypePlaintiff = plaintiff ?? EFileTexasSettingConstants.TaxWarrantPartyTypePlaintiff;

			countyEditPageWrapper.UiState(
				x => x.DropDownListWithId("taxwarrant_plaintiff").Select(taxWarrantPartyTypePlaintiff),
				x => x.DropDownListWithId("taxwarrant_coplaintiff").Select(taxWarrantPartyTypeCoPlaintiff),
				x => x.DropDownListWithId("taxwarrant_intervenor").Select(taxWarrantPartyTypeIntervenor),
				x => x.DropDownListWithId("taxwarrant_defendant").Select(taxWarrantPartyTypeDefendant),
				x => x.DropDownListWithId("taxwarrant_nopersonalliability").Select(taxWarrantPartyTypeNoPersonalLiability),
				x => x.DropDownListWithId("taxwarrant_purchaser").Select(taxWarrantPartyTypePurchaser),
				x => x.DropDownListWithId("taxwarrant_lienholder").Select(taxWarrantPartyTypeLienholder),
				x => x.DropDownListWithId("taxwarrant_judgmentlienholder").Select(taxWarrantPartyTypeJudgmentLienholder)
				);
			return new CountyEditPageWrapper(countyEditPageWrapper);
		}

		private static void WaitForTaxWarrantPartyTypesToPopulate(this CountyEditPageWrapper countyEditPageWrapper)
		{
			countyEditPageWrapper.UiState(x => x.WaitUntil(y => x.DropDownListWithId("taxwarrant_plaintiff").Options.Any(), 60, "waiting for taxwarrant party types to populate"));
		}
	}
}