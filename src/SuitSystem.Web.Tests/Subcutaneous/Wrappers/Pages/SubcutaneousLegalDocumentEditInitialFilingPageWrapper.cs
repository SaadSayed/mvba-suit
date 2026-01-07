using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousLegalDocumentEditInitialFilingPageWrapper
    {
        private readonly LegalDocumentConfigureModel _model;

        public SubcutaneousLegalDocumentEditInitialFilingPageWrapper(LegalDocumentConfigureModel model)
        {
            _model = model;
        }

        public SubcutaneousLegalDocumentEditInitialSuitFilingPageWrapper OpenSuitFilingCodeConfiguration() => new SubcutaneousLegalDocumentEditInitialSuitFilingPageWrapper(_model);

        public SubcutaneousLegalDocumentEditInitialTaxWarrantFilingPageWrapper OpenTaxWarrantFilingCodeConfiguration() => new SubcutaneousLegalDocumentEditInitialTaxWarrantFilingPageWrapper(_model);
    }
}