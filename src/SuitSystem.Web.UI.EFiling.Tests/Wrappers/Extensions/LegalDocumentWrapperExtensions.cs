using FluentBrowserAutomation;

using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.EFiling.Tests.Wrappers.Extensions
{
    public static class LegalDocumentWrapperExtensions
    {
        public static LegalDocumentEditPageWrapper ConfigureInitialFiling(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper)
        {
	        legalDocumentEditPageWrapper.UiState(x =>
	        {
		        if (!x.LinkWithId("btnConfigureInitialFiling").Exists().IsTrue || !x.LinkWithId("btnConfigureInitialFiling").IsVisible().IsTrue)
		        {
                    LegalDocumentEditPageWrapper.Controls.FilingTypeInitial(x).SelectIt();
			        LegalDocumentEditPageWrapper.Controls.Save(x).Click();
		        }
	        });
            legalDocumentEditPageWrapper.UiState(x => LegalDocumentEditPageWrapper.Controls.ConfigureInitialFiling(x).Click());
            return new LegalDocumentEditPageWrapper(legalDocumentEditPageWrapper);
        }

        private static void OpenConfiguration(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper, string buttonToClick, string buttonToCheck)
        {
            legalDocumentEditPageWrapper.UiState(x =>
            {
                x.NavigationControlWithId(buttonToClick).ClickAndWaitForAngular();
                x.WaitUntil(y => y.NavigationControlWithId(buttonToCheck).Exists().IsTrue);
            });
        }

        public static LegalDocumentEditPageWrapper OpenSuitFilingCodeConfiguration(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper)
        {
            OpenConfiguration(legalDocumentEditPageWrapper, "suitintervention_filing_edit", "suitintervention_filing_close");
            return new LegalDocumentEditPageWrapper(legalDocumentEditPageWrapper);
        }

        public static LegalDocumentEditPageWrapper CloseSuitFilingCodeConfiguration(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper)
        {
            OpenConfiguration(legalDocumentEditPageWrapper, "suitintervention_filing_close", "suitintervention_filing_edit");
            return new LegalDocumentEditPageWrapper(legalDocumentEditPageWrapper);
        }

        public static LegalDocumentEditPageWrapper OpenTaxWarrantFilingCodeConfiguration(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper)
        {
            OpenConfiguration(legalDocumentEditPageWrapper, "taxwarrant_filing_edit", "taxwarrant_filing_close");
            return new LegalDocumentEditPageWrapper(legalDocumentEditPageWrapper);
        }

        public static LegalDocumentEditPageWrapper CloseTaxWarrantFilingCodeConfiguration(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper)
        {
            OpenConfiguration(legalDocumentEditPageWrapper, "taxwarrant_filing_close", "taxwarrant_filing_edit");
            return new LegalDocumentEditPageWrapper(legalDocumentEditPageWrapper);
        }

        private static LegalDocumentEditPageWrapper SetUpFilingCode(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper, string caseType, int countyId, int? stateCourtId = null)
        {
            legalDocumentEditPageWrapper.UiState(
                x => x.SetDropDownListWithIdTo(caseType+ "_county_" + countyId + "_stateCourt_", EFileTexasSettingConstants.DocumentNameApplication),
                x => x.SetDropDownListWithIdTo("documentType_" + caseType + "_" + countyId + "_" + stateCourtId, EFileTexasSettingConstants.DocumentSecurity)
                );
            return new LegalDocumentEditPageWrapper(legalDocumentEditPageWrapper);
        }

        public static LegalDocumentEditPageWrapper SetUpSuitFilingCode(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper, int countyId, int? stateCourtId = null)
        {
            return legalDocumentEditPageWrapper.SetUpFilingCode("suitintervention", countyId, stateCourtId);
        }

        public static LegalDocumentEditPageWrapper SetUpTaxWarrantFilingCode(this LegalDocumentEditPageWrapper legalDocumentEditPageWrapper, int countyId, int? stateCourtId = null)
        {
            return legalDocumentEditPageWrapper.SetUpFilingCode("taxwarrant", countyId, stateCourtId);
        }
    }
}