using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousLegalDocumentEditInitialTaxWarrantFilingPageWrapper
    {
        private readonly LegalDocumentConfigureModel _model;

        public SubcutaneousLegalDocumentEditInitialTaxWarrantFilingPageWrapper(LegalDocumentConfigureModel model)
        {
            _model = model;
        }

        public SubcutaneousLegalDocumentEditInitialTaxWarrantFilingPageWrapper SetUpTaxWarrantFilingCode(int countyId, int? stateCourtId = null)
        {
            var locationMatches = _model.TaxWarrantFilingCodes.Where(x => x.County.Id == countyId && x.StateCourt?.Id == stateCourtId).ToList();
            var documentMatch = locationMatches.Single(x => x.Code.Value == EFileTexasSettingConstants.DocumentNameApplication);
            documentMatch.DocumentType.Code = documentMatch.DocumentType.Values.First(x => x.Value == EFileTexasSettingConstants.DocumentSecurity);

            var eFilingConfigurationModel = new SelectedEFilingCodes
            {
                FilingType = EFileTexasFilingType.Initial.Key,
                CountyId = countyId,
                CourtCode = documentMatch.CourtCode,
                EFileTexasConfigurationType = EFileTexasConfigurationType.SuitCaseType.Key,
                FilingCodeConfiguration = new CodeWithTypeModel
                {
                    Code = documentMatch.DocumentType.Code,
                    LegalDocumentId = documentMatch.LegalDocumentId,
                    DocumentType = documentMatch.DocumentType
                }
            };
            SubcutaneousEFilingConfigurationsControllerWrapper.SaveFilingCodeConfiguration(eFilingConfigurationModel);
            return this;
        }

        public SubcutaneousLegalDocumentEditInitialFilingPageWrapper CloseTaxWarrantFilingCodeConfiguration() => new SubcutaneousLegalDocumentEditInitialFilingPageWrapper(_model);
    }
}