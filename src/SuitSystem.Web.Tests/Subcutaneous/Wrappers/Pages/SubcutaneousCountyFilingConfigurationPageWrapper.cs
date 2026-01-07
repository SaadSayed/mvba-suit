using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyFilingConfigurationPageWrapper
    {
        private readonly CountyModel _model;

        public SubcutaneousCountyFilingConfigurationPageWrapper(CountyModel model)
        {
            _model = model;
        }

        public SubcutaneousCountyFilingConfigurationPageWrapper SetUpSuitFilingCodes()
        {
            var caseTypeCode = _model.EFilingConfig.CaseTypes.SuitCode.Code.Key;
            var eFileTexasConfigurationType = EFileTexasConfigurationType.SuitCaseType;
            var filingCodes = _model.EFilingConfig.SuitFilingType = GetFilingCodes(caseTypeCode, eFileTexasConfigurationType);

            if (filingCodes.Values.Any(x => x.Value == EFileTexasSettingConstants.DocumentNameApplication))
            {
                TrySetUpFiling(DocumentType.Citation, EFileTexasSettingConstants.DocumentNameApplication, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes, eFileTexasConfigurationType);
            }
            TrySetUpFiling(DocumentType.Petition, EFileTexasSettingConstants.DocumentNameApplication, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes, eFileTexasConfigurationType);
            return this;
        }

        public SubcutaneousCountyFilingConfigurationPageWrapper SetUpTaxWarrantFilingCodes()
        {
            var caseTypeCode = _model.EFilingConfig.CaseTypes.TaxWarrantCode.Code.Key;
            var eFileTexasConfigurationType = EFileTexasConfigurationType.TaxWarrantCaseType;
            var filingCodes = _model.EFilingConfig.TaxWarrantFilingType = GetFilingCodes(caseTypeCode, eFileTexasConfigurationType);

            if (filingCodes.Values.Any(x => x.Value == EFileTexasSettingConstants.DocumentNameApplication))
            {
                TrySetUpFiling(DocumentType.Citation, EFileTexasSettingConstants.DocumentNameApplication, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes, eFileTexasConfigurationType);
            }
            TrySetUpFiling(DocumentType.Petition, EFileTexasSettingConstants.DocumentNameApplication, EFileTexasSettingConstants.DocumentSecurity, caseTypeCode, filingCodes, eFileTexasConfigurationType);
            return this;
        }

        private void TrySetUpFiling(DocumentType documentType, string theirDocumentDescription, string theirDocumentSecurityDescription, string caseTypeCode, EFileTexasModelWithType filingCodes, EFileTexasConfigurationType configurationType)
        {
            if (filingCodes.Values.All(x => x.Value != theirDocumentDescription) ||
                filingCodes.Codes.All(x => x.Description != documentType.Description))
            {
                return;
            }

            var filingCode = new CodeWithTypeModel
            {
                Code = filingCodes.Values.First(x => x.Value == theirDocumentDescription),
                LegalDocumentId = filingCodes.Codes.First(x=>x.Description == documentType.Description).LegalDocumentId
            };
            var documentTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetDocumentTypes(new GetEFileTexasDocumentTypesAngular.Request(
                _model.Id.ToString(),
                null, _model.EFilingConfig.CourtCode.CourtCode,
                filingCode.Code.Key,
                null,
                false));

            filingCode.DocumentType = documentTypes;
            filingCode.DocumentType.Code = documentTypes.Values.First(x => x.Value == theirDocumentSecurityDescription);

            SubcutaneousEFilingConfigurationsControllerWrapper.SaveFilingCodeConfiguration(new SelectedEFilingCodes
            {
                CountyId = _model.Id,
                FilingType = _model.EFilingConfig.FilingType,
                EFileTexasConfigurationType = configurationType.Key,
                CourtCode = _model.EFilingConfig.CourtCode.CourtCode,
                CaseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key,
                CaseTypeCode = caseTypeCode,
                FilingCodeConfiguration = filingCode
            });
        }

        private EFileTexasModelWithType GetFilingCodes(string caseTypeCode, EFileTexasConfigurationType configurationType)
        {
            var filingCodes = SubcutaneousEFileTexasCodesControllerWrapper.GetFilingCodes(new GetEFileTexasFilingCodesAngular.Request(
                _model.Id.ToString(),
                null,
                _model.EFilingConfig.FilingType,
                configurationType.Key,
                _model.EFilingConfig.CourtCode.CourtCode,
                _model.EFilingConfig.CaseCategory.Code.Key,
                caseTypeCode,
                false));
            return filingCodes;
        }

        public SubcutaneousCountyEditPageWrapper CloseFilingCodeConfiguration() => new SubcutaneousCountyEditPageWrapper(_model);
    }
}