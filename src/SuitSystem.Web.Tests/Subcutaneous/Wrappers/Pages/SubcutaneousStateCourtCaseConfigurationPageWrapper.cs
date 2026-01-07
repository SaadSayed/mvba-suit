using System;
using System.Linq;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousStateCourtCaseConfigurationPageWrapper
    {
        private readonly ConfigureStateCourtEFilingModel _model;

        public SubcutaneousStateCourtCaseConfigurationPageWrapper(ConfigureStateCourtEFilingModel model)
        {
            _model = model;
        }

        public SubcutaneousStateCourtCaseConfigurationPageWrapper SetUpCaseConfiguration(string courtCodeLabel, string filerTypeLabel = null, string caseCategoryLabel = null)
        {
            var courtCode = SetCourtCode(courtCodeLabel);
            var filerTypeCode = SetFilerType(courtCode, filerTypeLabel);
            var caseCategoryCode = SetCaseCategory(courtCode, filerTypeCode, caseCategoryLabel);
            SetPaymentAccount();
            SetSuitType(courtCode, caseCategoryCode);
            SetRandomRemedyType(courtCode, caseCategoryCode);

            return this;
        }

        private void SetRandomRemedyType(string courtCode, string caseCategoryCode)
        {
            var remedyTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetRemedyTypes(new GetEFileTexasRemedyTypesAngular.Request(
                _model.CountyId.ToString(), 
                courtCode,
                caseCategoryCode,
                false));
            _model.EFilingConfig.RemedyType.Code = remedyTypes.Values[new Random().Next(remedyTypes.Values.Count)];
        }

        private string SetSuitType(string courtCode, string caseCategoryCode, string suitTypeLabel = null)
        {
            var caseTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetCaseTypes(new GetEFileTexasCaseTypesAngular.Request(
                _model.Id.ToString(),
                _model.CountyId.ToString(),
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

        private void SetPaymentAccount()
        {
            var paymentAccounts = _model.EFilingConfig.PaymentAccount;
            _model.EFilingConfig.PaymentAccount.SelectedValue = paymentAccounts.Values.First(x => x.Value == "waiver");
        }

        private string SetCaseCategory(string courtCode, string filerTypeCode, string caseCategoryLabel)
        {
            var caseCategories = SubcutaneousEFileTexasCodesControllerWrapper.GetCaseCategories(new GetEFileTexasCaseCategoriesAngular.Request(
                _model.Id.ToString(), 
                _model.CountyId.ToString(),
                courtCode,
                false));
            _model.EFilingConfig.CaseCategory.Code = caseCategories.Values.First(x => x.Value == (caseCategoryLabel ?? EFileTexasSettingConstants.CaseCategory));
            return _model.EFilingConfig.CaseCategory.Code.Key;
        }

        private string SetFilerType(string courtCode, string filerTypeLabel)
        {
            var filerTypeCodes = SubcutaneousEFileTexasCodesControllerWrapper.GetFilerTypeCodes(new GetEFileTexasFilerTypeCodesAngular.Request(
                _model.Id.ToString(),
                _model.CountyId.ToString(),
                courtCode,
                null,
                false));
            _model.EFilingConfig.FilerType.Code = filerTypeCodes.Values.First(x => x.Value == (filerTypeLabel ?? EFileTexasSettingConstants.FilerType));

            return _model.EFilingConfig.FilerType.Code.Key;
        }

        private string SetCourtCode(string courtCodeLabel)
        {
            var courtCodes = _model.EFilingConfig.CourtCode;
            _model.EFilingConfig.CourtCode.Code = courtCodes.Values.First(x => x.Value == courtCodeLabel);
            _model.EFilingConfig.CourtCode.CourtCode = _model.EFilingConfig.CourtCode.Code.Key;
            return _model.EFilingConfig.CourtCode.CourtCode;
        }

        public SubcutaneousStateCourtCaseConfigurationPageWrapper SaveCaseConfiguration()
        {
            SubcutaneousEFilingConfigurationsControllerWrapper.SaveEFilingConfiguration(_model.EFilingConfig);
            return this;
        }

        public SubcutaneousStateCourtCountyEditPageWrapper CloseCaseConfiguration() => new SubcutaneousStateCourtCountyEditPageWrapper(_model);

    }
}