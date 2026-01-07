using System;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper
    {
        private readonly CountyModel _model;

        public SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper(CountyModel model)
        {
            _model = model;
        }

        public SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper SetUpSuitCaseType(string suitCaseTypeLabel)
        {
            if (_model.EFilingConfig.CourtCode.CourtCode is null)
            {
                SetCourtCode();
            }

            var courtCode = _model.EFilingConfig.CourtCode.CourtCode;
            var caseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key;
            SetSuitType(courtCode, caseCategoryCode, suitCaseTypeLabel);

            return this;
        }

        private void SetCourtCode()
        {
            // court code comes from the first court linked to this county
            var county = IoCUtility.GetInstance<IMediator>().GetCounty(_model.Id);
            _model.EFilingConfig.StateCourtIds = county.Courts.Select(x => x.Id).ToList();
            var firstCourt = county.Courts.First();
            _model.EFilingConfig.StateCourtId = firstCourt.Id;
            var eFileTexasConfigurations = firstCourt.EFileTexasConfigurations.Where(x => x.County == county).ToList();
            _model.EFilingConfig.CourtCode.CourtCode = eFileTexasConfigurations.First(x => x.ConfigurationType == EFileTexasConfigurationType.Court).Code;
        }

        private string SetSuitType(string courtCode, string caseCategoryCode, string suitTypeLabel = null)
        {
            var caseTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetCaseTypes(new GetEFileTexasCaseTypesAngular.Request(
                _model.EFilingConfig.StateCourtId?.ToString(),
                _model.Id.ToString(),
                courtCode,
                caseCategoryCode,
                false,
                false));
            if (suitTypeLabel is null)
            {
                _model.EFilingConfig.CaseTypes.SuitCode.Code = caseTypes.Values[new Random().Next(caseTypes.Values.Count)];
            }
            else
            {
                _model.EFilingConfig.CaseTypes.SuitCode.Code = caseTypes.Values.First(x => x.Value == suitTypeLabel);
            }

            return _model.EFilingConfig.CaseTypes.SuitCode.Code.Key;
        }

        public SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper SetUpTaxWarrantCaseType(string taxWarrantCaseTypeLabel = null)
        {
            if (_model.EFilingConfig.CourtCode.CourtCode is null)
            {
                SetCourtCode();
            }

            var courtCode = _model.EFilingConfig.CourtCode.CourtCode;
            var caseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key;
            SetTaxWarrantType(courtCode, caseCategoryCode, taxWarrantCaseTypeLabel ?? EFileTexasSettingConstants.TaxWarrantCaseType);

            return this;
        }

        private string SetTaxWarrantType(string courtCode, string caseCategoryCode, string taxWarrantTypeLabel = null)
        {
            var caseTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetCaseTypes(new GetEFileTexasCaseTypesAngular.Request(
                _model.EFilingConfig.StateCourtId?.ToString(),
                _model.Id.ToString(),
                courtCode,
                caseCategoryCode,
                false,
                false));
            if (!(taxWarrantTypeLabel is null))
            {
                _model.EFilingConfig.CaseTypes.TaxWarrantCode.Code = caseTypes.Values.First(x => x.Value == taxWarrantTypeLabel);
            }
            else
            {
                _model.EFilingConfig.CaseTypes.TaxWarrantCode.Code = caseTypes.Values[new Random().Next(caseTypes.Values.Count)];
            }

            return _model.EFilingConfig.CaseTypes.TaxWarrantCode.Code.Key;
        }
        public SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper SaveCaseConfiguration()
        {
            _model.EFilingConfig.FilingType = EFileTexasFilingType.Subsequent.Key;
            SubcutaneousEFilingConfigurationsControllerWrapper.SaveEFilingConfiguration(_model.EFilingConfig);
            return this;
        }

        public SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper CloseCaseConfiguration() => new SubcutaneousCountyStateCourtsCaseConfigurationPageWrapper(_model);

        public SubcutaneousCountyStateCourtsPartyConfigurationPageWrapper OpenPartyConfiguration() => new SubcutaneousCountyStateCourtsPartyConfigurationPageWrapper(_model);
        public SubcutaneousCountyStateCourtsFilingConfigurationPageWrapper OpenFilingCodeConfiguration() => new SubcutaneousCountyStateCourtsFilingConfigurationPageWrapper(_model);

    }
}