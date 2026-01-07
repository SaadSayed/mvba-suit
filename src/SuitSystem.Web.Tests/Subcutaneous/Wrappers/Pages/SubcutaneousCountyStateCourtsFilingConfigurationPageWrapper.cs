using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyStateCourtsFilingConfigurationPageWrapper
    {
        private readonly CountyModel _model;

        public SubcutaneousCountyStateCourtsFilingConfigurationPageWrapper(CountyModel model)
        {
            _model = model;
        }

        public SubcutaneousCountyStateCourtsFilingConfigurationPageWrapper SetUpSuitFilingCodes()
        {
            var caseTypeCode = _model.EFilingConfig.CaseTypes.SuitCode.Code.Key;
            var filingCodes = _model.EFilingConfig.SuitFilingType = GetFilingCodes(caseTypeCode);


            TrySetUpFiling(DocumentType.Judgment, EFileTexasSettingConstants.DocumentNameRequest, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes);
            TrySetUpFiling(DocumentType.Citation, EFileTexasSettingConstants.DocumentNameAmendedFiling, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes);
            return this;
        }

        public SubcutaneousCountyStateCourtsFilingConfigurationPageWrapper SetUpTaxWarrantFilingCodes()
        {
            var caseTypeCode = _model.EFilingConfig.CaseTypes.TaxWarrantCode.Code.Key;
            var filingCodes = _model.EFilingConfig.TaxWarrantFilingType = GetFilingCodes(caseTypeCode);

            TrySetUpFiling(DocumentType.Citation, EFileTexasSettingConstants.DocumentNameAmendedFiling, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes);
            TrySetUpFiling(DocumentType.CertifiedTaxAffidavit, EFileTexasSettingConstants.DocumentNameRequest, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes);

            return this;
        }

        private EFileTexasModelWithType GetFilingCodes(string caseTypeCode)
        {
            var filingCodes = SubcutaneousEFileTexasCodesControllerWrapper.GetFilingCodes(new GetEFileTexasFilingCodesAngular.Request(
                _model.Id.ToString(),
                _model.EFilingConfig.StateCourtId.ToString(),
                _model.EFilingConfig.FilingType,
                EFileTexasConfigurationType.SuitCaseType.Key,
                _model.EFilingConfig.CourtCode.CourtCode,
                _model.EFilingConfig.CaseCategory.Code.Key,
                caseTypeCode,
                false));
            return filingCodes;
        }

        private void TrySetUpFiling(DocumentType documentType, string theirDocumentDescription, string theirDocumentSecurityDescription, string caseTypeCode, EFileTexasModelWithType filingCodes)
        {
            if (filingCodes.Values.All(x => x.Value != EFileTexasSettingConstants.DocumentNameRequest) || 
                filingCodes.Codes.All(x => x.Description != documentType.Description))
            {
                return;
            }

            var valuesWithTheirDescription = filingCodes.Values.Where(x => x.Value == theirDocumentDescription).ToList();
            var codesWithDocumentDescription = filingCodes.Codes.Where(x => x.Description == documentType.Description).ToList();
            var filingCode = new CodeWithTypeModel
            {
                Code = valuesWithTheirDescription.First(),
                LegalDocumentId = codesWithDocumentDescription.First().LegalDocumentId
            };
            var documentTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetDocumentTypes(new GetEFileTexasDocumentTypesAngular.Request(
                _model.Id.ToString(),
                _model.EFilingConfig.StateCourtId.ToString(), 
                _model.EFilingConfig.CourtCode.CourtCode,
                filingCode.Code.Key,
                null,
                false));

            filingCode.DocumentType = documentTypes;
            filingCode.DocumentType.Code = documentTypes.Values.First(x => x.Value == theirDocumentSecurityDescription);

            SubcutaneousEFilingConfigurationsControllerWrapper.SaveFilingCodeConfiguration(new SelectedEFilingCodes
            {
                CountyId = _model.Id,
                StateCourtId = _model.EFilingConfig.StateCourtId,
                FilingType = _model.EFilingConfig.FilingType,
                EFileTexasConfigurationType = EFileTexasConfigurationType.SuitCaseType.Key,
                CourtCode = _model.EFilingConfig.CourtCode.CourtCode,
                CaseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key,
                CaseTypeCode = caseTypeCode,
                FilingCodeConfiguration = filingCode
            });
        }

        public SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper CloseFilingCodeConfiguration() => new SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper(_model);
    }
}