using System;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.EFiling.Tests.Wrappers.Extensions
{
	public static class StateCourtEditWrapperExtensions
	{
		public static StateCourtEditPageWrapper CloseCaseConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CloseConfiguration("caseConfiguration_close", "caseConfiguration_save");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		private static void CloseConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string buttonToClick, string buttonToCheck)
		{
			stateCourtEditPageWrapper.UiState(x =>
			{
				x.NavigationControlWithId(buttonToClick).ScrollToIt(-50);
				x.NavigationControlWithId(buttonToClick).ClickAndWaitForAngular();
				x.WaitUntil(y => y.NavigationControlWithId(buttonToCheck).IsVisible().IsFalse);
			});
		}

		public static StateCourtEditPageWrapper CloseFilingCodeConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.UiState(x => x.NavigationControlWithId("filingConfiguration_copy").ScrollToIt(200));
			stateCourtEditPageWrapper.CloseConfiguration("filingConfiguration_close", "filingConfiguration_copy");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper ClosePartyConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CloseConfiguration("partyConfiguration_close", "partyConfiguration_copy");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper CopyCaseConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CopyPasteConfiguration("caseConfiguration_copy");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper CopyFilingCodeConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CopyPasteConfiguration("filingConfiguration_copy");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper CopyPartyConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CopyPasteConfiguration("partyConfiguration_copy");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		private static void CopyPasteConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string buttonToClick)
		{
			stateCourtEditPageWrapper.UiState(
				x => x.NavigationControlWithId(buttonToClick).ScrollToIt(-50),
				x => x.NavigationControlWithId(buttonToClick).ClickAndWaitForAngular(),
				x => x.WaitForPendingRequests(5000)
				);
		}

		public static StateCourtEditPageWrapper EnableEfiling(this StateCourtEditPageWrapper stateCourtEditPageWrapper, bool enable)
		{
			stateCourtEditPageWrapper.UiState(x => x.CheckBoxWithId("eFilingEnabled").CheckedState().SetValueTo(enable));
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper OpenCaseConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.OpenConfiguration("caseConfiguration_edit", "caseConfiguration_save");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		private static void OpenConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string buttonToClick, string buttonToCheck)
		{
			stateCourtEditPageWrapper.UiState(x =>
			{
				x.WaitForPendingRequests();
				x.NavigationControlWithId(buttonToClick).ClickAndWaitForAngular();
				x.WaitForPendingRequests();
				x.WaitUntil(y => y.NavigationControlWithId(buttonToCheck).Exists().IsTrue);
			});
		}

		public static StateCourtEditPageWrapper OpenFilingCodeConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.OpenConfiguration("filingConfiguration_edit", "filingConfiguration_copy");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper OpenPartyConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.OpenConfiguration("partyConfiguration_edit", "partyConfiguration_copy");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper PasteCaseConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CopyPasteConfiguration("caseConfiguration_paste");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper PasteFilingCodeConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CopyPasteConfiguration("filingConfiguration_paste");
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper PastePartyConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.CopyPasteConfiguration("partyConfiguration_paste");
			stateCourtEditPageWrapper.UiState(x => x.get_success_message_angular(SaveStateCourtEFilingPartyConfigurations.PastePartyConfigurationsMessage));
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		private static void ResetCaseCategoryIfNeeded(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.UiState(x => x.WaitUntil(y => x.DropDownListWithId("suitCaseTypeCode").Options.Any(), 60, "waiting for suit case types to populate"));
			stateCourtEditPageWrapper.UiState(x => x.WaitUntil(y => x.DropDownListWithId("taxWarrantCaseTypeCode").Options.Any(), 60, "waiting for tax warrant case types to populate"));
		}

		private static void ResetCourtCodeIfNeeded(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.UiState(x => x.WaitUntil(y => x.DropDownListWithId("filerTypeCode").Options.Any(), 60, "waiting for filer types to populate"));
			stateCourtEditPageWrapper.UiState(x => x.WaitUntil(y => x.DropDownListWithId("caseCategoryCode").Options.Any(), 60, "waiting for case categories to populate"));
		}

		private static void ResetSuitCaseTypeCodeIfNeeded(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			stateCourtEditPageWrapper.UiState(x => x.WaitUntil(y => x.DropDownListWithId("suitintervention_plaintiff").Options.Any(), 60, "waiting for suit intervention plaintiff types to populate"));
			stateCourtEditPageWrapper.UiState(x => x.WaitUntil(y =>
			{
				// just want the section to populate
				var anyDocumentTypeDdl = y.DropDownLists().First(z => z.Id.StartsWith("documentType_suitintervention_"));
				return anyDocumentTypeDdl.Options.Any();
			}, 60, "waiting for suit intervention documents to populate"));
		}

		public static StateCourtEditPageWrapper SetUpCaseConfiguration(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string courtCode, string filerType = null, string caseCategory = null)
		{
			stateCourtEditPageWrapper.CourtCode = courtCode;
			var type = filerType ?? EFileTexasSettingConstants.FilerType;
			stateCourtEditPageWrapper.CaseCategoryCode = caseCategory ?? EFileTexasSettingConstants.CaseCategory;

			stateCourtEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("courtCode",stateCourtEditPageWrapper.CourtCode),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			stateCourtEditPageWrapper.ResetCourtCodeIfNeeded();
			stateCourtEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("filerTypeCode",type),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			stateCourtEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("caseCategoryCode",stateCourtEditPageWrapper.CaseCategoryCode),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			stateCourtEditPageWrapper.ResetCaseCategoryIfNeeded();
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper SetUpSuitCaseType(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string suitCaseType = null)
		{
			stateCourtEditPageWrapper.SuitCaseTypeCode = suitCaseType ?? EFileTexasSettingConstants.SuitCaseType;
			stateCourtEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("suitCaseTypeCode",stateCourtEditPageWrapper.SuitCaseTypeCode),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			stateCourtEditPageWrapper.ResetSuitCaseTypeCodeIfNeeded();
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper SetUpSuitFilingCodes(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			var judgmentKey = DocumentType.Judgment.Description.Replace(" ", "").ToLower();
			var citationKey = DocumentType.Citation.Description.Replace(" ","").ToLower();
			stateCourtEditPageWrapper.UiState(
				x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5000)),
				x => x.SetDropDownListWithIdTo("suitintervention_" + judgmentKey,EFileTexasSettingConstants.DocumentNameRequest),
				x => x.SetDropDownListWithIdTo("documentType_suitintervention_" + judgmentKey,EFileTexasSettingConstants.DocumentSecurity),
				x => x.SetDropDownListWithIdTo("suitintervention_" + citationKey,EFileTexasSettingConstants.DocumentNameAmendedFiling),
				x => x.SetDropDownListWithIdTo("documentType_suitintervention_" + citationKey,EFileTexasSettingConstants.DocumentSecurity)
				);
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper SetUpSuitFilingCodes(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string documentType, string value, string security)
		{
			stateCourtEditPageWrapper.UiState(
				x => x.DropDownListWithId("suitintervention_" + documentType.Replace(" ", "").ToLower()).Select(value),
				x => x.DropDownListWithId("documentType_suitintervention_" + documentType.Replace(" ", "").ToLower()).Select(security)
				);
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper SetUpSuitPartyTypes(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string plaintiff = null, string coplaintiff = null, string intervenor = null, string defendant = null, string noPersonalLiability = null, string purchaser = null, string lienholder = null, string judgmentLienholder = null)
		{
			var suitPartyTypeCoPlaintiff = coplaintiff ?? EFileTexasSettingConstants.SuitPartyTypeCoPlaintiff;
			var suitPartyTypePurchaser = purchaser ?? EFileTexasSettingConstants.SuitPartyTypePurchaser;
			var suitPartyTypeDefendant = defendant ?? EFileTexasSettingConstants.SuitPartyTypeDefendant;
			var suitPartyTypeIntervenor = intervenor ?? EFileTexasSettingConstants.SuitPartyTypeIntervenor;
			var suitPartyTypeLienholder = lienholder ?? EFileTexasSettingConstants.SuitPartyTypeLienholder;
			var suitPartyTypeJudgmentLienholder = judgmentLienholder ?? EFileTexasSettingConstants.SuitPartyTypeJudgmentLienholder;
			var suitPartyTypeNoPersonalLiability = noPersonalLiability ?? EFileTexasSettingConstants.SuitPartyTypeNoPersonalLiability;
			var suitPartyTypePlaintiff = plaintiff ?? EFileTexasSettingConstants.SuitPartyTypePlaintiff;

			stateCourtEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("suitintervention_plaintiff",suitPartyTypePlaintiff),
				x => x.SetDropDownListWithIdTo("suitintervention_coplaintiff",suitPartyTypeCoPlaintiff),
				x => x.SetDropDownListWithIdTo("suitintervention_intervenor",suitPartyTypeIntervenor),
				x => x.SetDropDownListWithIdTo("suitintervention_defendant",suitPartyTypeDefendant),
				x => x.SetDropDownListWithIdTo("suitintervention_nopersonalliability",suitPartyTypeNoPersonalLiability),
				x => x.SetDropDownListWithIdTo("suitintervention_purchaser",suitPartyTypePurchaser),
				x => x.SetDropDownListWithIdTo("suitintervention_lienholder",suitPartyTypeLienholder),
				x => x.SetDropDownListWithIdTo("suitintervention_judgmentlienholder",suitPartyTypeJudgmentLienholder)
				);
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper SetUpTaxWarrantCaseType(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string taxWarrantCaseType = null)
		{
			stateCourtEditPageWrapper.TaxWarrantCaseTypeCode = taxWarrantCaseType ?? EFileTexasSettingConstants.TaxWarrantCaseType;
			stateCourtEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("taxWarrantCaseTypeCode",stateCourtEditPageWrapper.TaxWarrantCaseTypeCode),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests());
			stateCourtEditPageWrapper.ResetSuitCaseTypeCodeIfNeeded();
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper SetUpTaxWarrantFilingCodes(this StateCourtEditPageWrapper stateCourtEditPageWrapper)
		{
			var civilCaseInfoSheet = new string(DocumentType.Citation.Description.ToLower().Where(char.IsLetter).ToArray());
			const string certifiedTaxAffidavit = "certifiedtaxaffidavit";
			stateCourtEditPageWrapper.UiState(
				x => x.SetDropDownListWithIdTo("taxwarrant_" + civilCaseInfoSheet,EFileTexasSettingConstants.DocumentNameAmendedFiling),
				x => x.SetDropDownListWithIdTo("documentType_taxwarrant_" + civilCaseInfoSheet,EFileTexasSettingConstants.DocumentSecurity),
				x => x.SetDropDownListWithIdTo("taxwarrant_" + certifiedTaxAffidavit,EFileTexasSettingConstants.DocumentNameRequest),
				x => x.SetDropDownListWithIdTo("documentType_taxwarrant_" + certifiedTaxAffidavit,EFileTexasSettingConstants.DocumentSecurity)
				);
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}

		public static StateCourtEditPageWrapper SetUpTaxWarrantPartyTypes(this StateCourtEditPageWrapper stateCourtEditPageWrapper, string coplaintiff = null, string defendant = null, string intervenor = null, string lienholder = null, string judgmentLienholder = null, string noPersonalLiability = null, string plaintiff = null, string purchaser = null)
		{
			var taxWarrantPartyTypeCoPlaintiff = coplaintiff ?? EFileTexasSettingConstants.TaxWarrantPartyTypeCoPlaintiff;
			var taxWarrantPartyTypePurchaser = purchaser ?? EFileTexasSettingConstants.TaxWarrantPartyTypePurchaser;
			var taxWarrantPartyTypeDefendant = defendant ?? EFileTexasSettingConstants.TaxWarrantPartyTypeDefendant;
			var taxWarrantPartyTypeIntervenor = intervenor ?? EFileTexasSettingConstants.TaxWarrantPartyTypeIntervenor;
			var taxWarrantPartyTypeLienholder = lienholder ?? EFileTexasSettingConstants.TaxWarrantPartyTypeLienholder;
			var taxWarrantPartyTypeJudgmentLienholder = judgmentLienholder ?? EFileTexasSettingConstants.TaxWarrantPartyTypeJudgmentLienholder;
			var taxWarrantPartyTypeNoPersonalLiability = noPersonalLiability ?? EFileTexasSettingConstants.TaxWarrantPartyTypeNoPersonalLiability;
			var taxWarrantPartyTypePlaintiff = plaintiff ?? EFileTexasSettingConstants.TaxWarrantPartyTypePlaintiff;
			stateCourtEditPageWrapper.UiState(
				x => x.WaitForPendingRequests(5000),
				x => x.SetDropDownListWithIdTo("taxwarrant_plaintiff",taxWarrantPartyTypePlaintiff),
				x => x.SetDropDownListWithIdTo("taxwarrant_coplaintiff",taxWarrantPartyTypeCoPlaintiff),
				x => x.SetDropDownListWithIdTo("taxwarrant_intervenor",taxWarrantPartyTypeIntervenor),
				x => x.SetDropDownListWithIdTo("taxwarrant_defendant",taxWarrantPartyTypeDefendant),
				x => x.SetDropDownListWithIdTo("taxwarrant_nopersonalliability",taxWarrantPartyTypeNoPersonalLiability),
				x => x.SetDropDownListWithIdTo("taxwarrant_purchaser",taxWarrantPartyTypePurchaser),
				x => x.SetDropDownListWithIdTo("taxwarrant_lienholder",taxWarrantPartyTypeLienholder),
				x => x.SetDropDownListWithIdTo("taxwarrant_judgmentlienholder",taxWarrantPartyTypeJudgmentLienholder)
				);
			return new StateCourtEditPageWrapper(stateCourtEditPageWrapper);
		}
    }
}