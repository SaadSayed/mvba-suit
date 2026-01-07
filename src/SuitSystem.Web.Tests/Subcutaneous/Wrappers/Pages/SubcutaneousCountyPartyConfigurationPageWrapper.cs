using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyPartyConfigurationPageWrapper
    {
        private readonly CountyModel _model;

        public SubcutaneousCountyPartyConfigurationPageWrapper(CountyModel model)
        {
            _model = model;
        }

        public SubcutaneousCountyPartyConfigurationPageWrapper SetUpSuitPartyTypes(string plaintiff = null, string coplaintiff = null, string intervenor = null, string defendant = null, string noPersonalLiability = null, string purchaser = null, string lienholder = null, string judgmentLienholder = null)
        {
            var suitPartyTypeCoPlaintiff = coplaintiff ?? EFileTexasSettingConstants.SuitPartyTypeCoPlaintiff;
            var suitPartyTypePurchaser = purchaser ?? EFileTexasSettingConstants.SuitPartyTypePurchaser;
            var suitPartyTypeDefendant = defendant ?? EFileTexasSettingConstants.SuitPartyTypeDefendant;
            var suitPartyTypeIntervenor = intervenor ?? EFileTexasSettingConstants.SuitPartyTypeIntervenor;
            var suitPartyTypeLienholder = lienholder ?? EFileTexasSettingConstants.SuitPartyTypeLienholder;
            var suitPartyTypeJudgmentLienholder = judgmentLienholder ?? EFileTexasSettingConstants.SuitPartyTypeJudgmentLienholder;
            var suitPartyTypeNoPersonalLiability = noPersonalLiability ?? EFileTexasSettingConstants.SuitPartyTypeNoPersonalLiability;
            var suitPartyTypePlaintiff = plaintiff ?? EFileTexasSettingConstants.SuitPartyTypePlaintiff;

            var partyTypes = GetPartyTypesConfiguration(_model.EFilingConfig.CaseTypes.SuitCode.Code.Key);

            SetUpSuitPartyType(suitPartyTypeCoPlaintiff, SuitCaseEntityType.CoPlaintiff, partyTypes.Values);
            SetUpSuitPartyType(suitPartyTypePurchaser, SuitCaseEntityType.Purchaser, partyTypes.Values);
            SetUpSuitPartyType(suitPartyTypeDefendant, SuitCaseEntityType.Defendant, partyTypes.Values);
            SetUpSuitPartyType(suitPartyTypeIntervenor, SuitCaseEntityType.Intervenor, partyTypes.Values);
            SetUpSuitPartyType(suitPartyTypeLienholder, SuitCaseEntityType.Lienholder, partyTypes.Values);
            SetUpSuitPartyType(suitPartyTypeJudgmentLienholder, SuitCaseEntityType.JudgmentLienholder, partyTypes.Values);
            SetUpSuitPartyType(suitPartyTypeNoPersonalLiability, SuitCaseEntityType.NoPersonalLiability, partyTypes.Values);
            SetUpSuitPartyType(suitPartyTypePlaintiff, SuitCaseEntityType.Plaintiff, partyTypes.Values);

            _model.EFilingConfig.SuitPartyType = GetPartyTypesConfiguration(_model.EFilingConfig.CaseTypes.SuitCode.Code.Key);
            return this;
        }

        public SubcutaneousCountyPartyConfigurationPageWrapper SetUpTaxWarrantPartyTypes(string plaintiff = null, string coplaintiff = null, string intervenor = null, string defendant = null, string noPersonalLiability = null, string purchaser = null, string lienholder = null, string judgmentLienholder = null)
        {
            var partyTypeCoPlaintiff = coplaintiff ?? EFileTexasSettingConstants.TaxWarrantPartyTypeCoPlaintiff;
            var partyTypePurchaser = purchaser ?? EFileTexasSettingConstants.TaxWarrantPartyTypePurchaser;
            var partyTypeDefendant = defendant ?? EFileTexasSettingConstants.TaxWarrantPartyTypeDefendant;
            var partyTypeIntervenor = intervenor ?? EFileTexasSettingConstants.TaxWarrantPartyTypeIntervenor;
            var partyTypeLienholder = lienholder ?? EFileTexasSettingConstants.TaxWarrantPartyTypeIntervenor;
            var partyTypeJudgmentLienholder = judgmentLienholder ?? EFileTexasSettingConstants.TaxWarrantPartyTypeJudgmentLienholder;
            var partyTypeNoPersonalLiability = noPersonalLiability ?? EFileTexasSettingConstants.TaxWarrantPartyTypeNoPersonalLiability;
            var partyTypePlaintiff = plaintiff ?? EFileTexasSettingConstants.TaxWarrantPartyTypePlaintiff;

            var partyTypes = GetPartyTypesConfiguration(_model.EFilingConfig.CaseTypes.TaxWarrantCode.Code.Key);

            SetUpTaxWarrantPartyType(partyTypeCoPlaintiff, SuitCaseEntityType.CoPlaintiff, partyTypes.Values);
            SetUpTaxWarrantPartyType(partyTypePurchaser, SuitCaseEntityType.Purchaser, partyTypes.Values);
            SetUpTaxWarrantPartyType(partyTypeDefendant, SuitCaseEntityType.Defendant, partyTypes.Values);
            SetUpTaxWarrantPartyType(partyTypeIntervenor, SuitCaseEntityType.Intervenor, partyTypes.Values);
            SetUpTaxWarrantPartyType(partyTypeLienholder, SuitCaseEntityType.Lienholder, partyTypes.Values);
            SetUpTaxWarrantPartyType(partyTypeJudgmentLienholder, SuitCaseEntityType.JudgmentLienholder, partyTypes.Values);
            SetUpTaxWarrantPartyType(partyTypeNoPersonalLiability, SuitCaseEntityType.NoPersonalLiability, partyTypes.Values);
            SetUpTaxWarrantPartyType(partyTypePlaintiff, SuitCaseEntityType.Plaintiff, partyTypes.Values);

            _model.EFilingConfig.SuitPartyType = GetPartyTypesConfiguration(_model.EFilingConfig.CaseTypes.TaxWarrantCode.Code.Key);
            return this;
        }

        private EFileTexasModelWithType GetPartyTypesConfiguration(string caseTypeCode)
        {
            var partyTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetPartyTypes(new GetEFileTexasPartyTypesAngular.Request(
                _model.Id.ToString(), 
                null,
                _model.EFilingConfig.FilingType,
                EFileTexasConfigurationType.SuitCaseType.Key,
                _model.EFilingConfig.CourtCode.CourtCode,
                caseTypeCode,
                false));
            return partyTypes;
        }

        private void SetUpSuitPartyType(string description, SuitCaseEntityType type, IReadOnlyList<CodeModel> partyTypes)
        {
            var match = partyTypes.First(x=>x.Value == description);
            SubcutaneousEFilingConfigurationsControllerWrapper.SavePartyConfiguration(new SelectedEFilingCodes
            {
                CountyId = _model.Id,
                FilingType = _model.EFilingConfig.FilingType,
                EFileTexasConfigurationType = EFileTexasConfigurationType.SuitCaseType.Key,
                PartyConfiguration = new CodeWithTypeModel
                {
                    Code = match,
                    Type = type.Key
                }
            });
        }

        private void SetUpTaxWarrantPartyType(string description, SuitCaseEntityType type, IReadOnlyList<CodeModel> partyTypes)
        {
            var match = partyTypes.First(x=>x.Value == description);
            SubcutaneousEFilingConfigurationsControllerWrapper.SavePartyConfiguration(new SelectedEFilingCodes
            {
                CountyId = _model.Id,
                FilingType = _model.EFilingConfig.FilingType,
                EFileTexasConfigurationType = EFileTexasConfigurationType.TaxWarrantCaseType.Key,
                PartyConfiguration = new CodeWithTypeModel
                {
                    Code = match,
                    Type = type.Key
                }
            });
        }

        public SubcutaneousCountyPartyConfigurationPageWrapper CopyPartyConfiguration()
        {
            var request = new CopyEFilingConfigurationAngular.Request
            {
                CountyId = _model.Id.ToString(),
                StateCourtIds = _model.EFilingConfig.StateCourtIds,
                FilingType = _model.EFilingConfig.FilingType
            };
            SubcutaneousEFilingConfigurationsControllerWrapper.CopyEFilingConfiguration(request);
            return this;
        }

        public SubcutaneousCountyListPageWrapper ReturnToCountyList() => new SubcutaneousCountyListPageWrapper();

        public SubcutaneousCountyPartyConfigurationPageWrapper PastePartyConfiguration()
        {
            var request = new SelectedEFilingCodes
            {
                CountyId = _model.Id,
                FilingType = _model.EFilingConfig.FilingType
            };
            _model.EFilingConfig = SubcutaneousEFilingConfigurationsControllerWrapper.PastePartyConfigurations(request);
            return this;
        }

        public SubcutaneousCountyEditPageWrapper ClosePartyConfiguration() => new SubcutaneousCountyEditPageWrapper(_model);

        public SubcutaneousCountyPartyConfigurationPageWrapper Do(params Action<CountyModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }
    }
}