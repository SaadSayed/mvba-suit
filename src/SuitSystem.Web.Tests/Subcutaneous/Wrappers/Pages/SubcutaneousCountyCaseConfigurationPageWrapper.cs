using System;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousCountyCaseConfigurationPageWrapper
    {
        private readonly CountyModel _model;

        public SubcutaneousCountyCaseConfigurationPageWrapper(CountyModel model)
        {
            _model = model;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper EnableEfiling(bool enabled)
        {
            _model.EFilingConfig.EFilingEnabled = enabled;
            return this;
        }
        public SubcutaneousCountyCaseConfigurationPageWrapper EnableEfilingLink(bool enabled)
        {
            _model.EFilingConfig.EFilingLinkEnabled = enabled;
            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper SetUpEFileTexasConfiguration(string courtCode, string caseType = null)
        {
            SetUpCaseConfiguration(courtCode ?? EFileTexasSettingConstants.CountyCourt)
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
            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper SetUpCaseConfiguration(string courtCodeLabel, string filerTypeLabel = null, string caseCategoryLabel = null)
        {
            var courtCode = SetCourtCode(courtCodeLabel);
            SetFilerType(courtCode, filerTypeLabel);
            var caseCategoryCode= SetCaseCategory(courtCode, caseCategoryLabel);
            SetPaymentAccount();
            SetSuitType(courtCode, caseCategoryCode);
            SetRandomRemedyType(courtCode, caseCategoryCode);

            return this;
        }

        private void SetRandomRemedyType(string courtCode, string caseCategoryCode)
        {
            var remedyTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetRemedyTypes(new GetEFileTexasRemedyTypesAngular.Request(
                _model.Id.ToString(), 
                courtCode,
                caseCategoryCode,
                false));
            _model.EFilingConfig.RemedyType.Code = remedyTypes.Values[new Random().Next(remedyTypes.Values.Count)];
        }

        private string SetSuitType(string courtCode, string caseCategoryCode, string suitTypeLabel = null)
        {
            var caseTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetCaseTypes(new GetEFileTexasCaseTypesAngular.Request(null,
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

        private string SetTaxWarrantType(string courtCode, string caseCategoryCode, string taxWarrantTypeLabel = null)
        {
            var caseTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetCaseTypes(new GetEFileTexasCaseTypesAngular.Request(null,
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

        private void SetPaymentAccount()
        {
            var paymentAccounts = _model.EFilingConfig.PaymentAccount;
            if (paymentAccounts is null || !paymentAccounts.Values.Any())
            {
                paymentAccounts = _model.EFilingConfig.PaymentAccount = IoCUtility.GetInstance<IMediator>().Send(new GetEFileTexasPaymentAccountsForCourtDropDownList.Request(null)).Result;
            }
            _model.EFilingConfig.PaymentAccount.SelectedValue = paymentAccounts.Values.First(x => x.Value == "waiver");
        }

        private string SetCaseCategory(string courtCode, string caseCategoryLabel)
        {
            var caseCategories = SubcutaneousEFileTexasCodesControllerWrapper.GetCaseCategories(new GetEFileTexasCaseCategoriesAngular.Request(null,
                _model.Id.ToString(),
                courtCode,
                false));
            _model.EFilingConfig.CaseCategory.Code = caseCategories.Values.First(x => x.Value == (caseCategoryLabel ?? EFileTexasSettingConstants.CaseCategory));
            return _model.EFilingConfig.CaseCategory.Code.Key;
        }

        private string SetFilerType(string courtCode, string filerTypeLabel)
        {
            var filerTypeCodes = SubcutaneousEFileTexasCodesControllerWrapper.GetFilerTypeCodes(new GetEFileTexasFilerTypeCodesAngular.Request(null,
                _model.Id.ToString(),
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

        public SubcutaneousCountyCaseConfigurationPageWrapper SetUpSuitCaseType(string suitCaseTypeLabel)
        {
            var courtCode = _model.EFilingConfig.CourtCode.CourtCode;
            var caseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key;
            SetSuitType(courtCode, caseCategoryCode, suitCaseTypeLabel);

            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper SetUpTaxWarrantCaseType(string taxWarrantCaseTypeLabel=null)
        {
            var courtCode = _model.EFilingConfig.CourtCode.CourtCode;
            var caseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key;
            SetTaxWarrantType(courtCode, caseCategoryCode, taxWarrantCaseTypeLabel ?? EFileTexasSettingConstants.TaxWarrantCaseType);

            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper SetUpRemedyType()
        {
            var courtCode = _model.EFilingConfig.CourtCode.CourtCode;
            var caseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key;
            // var suitTypeCode = _model.EFilingConfig.CaseTypes.SuitCode.Code.Key;

            SetRandomRemedyType(courtCode, caseCategoryCode);
            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper SetUpDamageAmountTypes()
        {
            var courtCode = _model.EFilingConfig.CourtCode.CourtCode;
            var caseCategoryCode = _model.EFilingConfig.CaseCategory.Code.Key;
            var damageAmountTypes = SubcutaneousEFileTexasCodesControllerWrapper.GetDamageAmountTypes(new GetEFileTexasDamageAmountTypesAngular.Request
            {
                CountyId = _model.Id.ToString(),
                CourtCode = courtCode,
                CaseCategoryCode = caseCategoryCode,
                CompareNameOnly = true
            });

            _model.EFilingConfig.DamageAmountType = damageAmountTypes;

            var low = damageAmountTypes.Codes.First(x => x.Description == DamageAmountType.Low.DisplayDescription);
            var medium = damageAmountTypes.Codes.First(x => x.Description == DamageAmountType.Medium.DisplayDescription);
            var high = damageAmountTypes.Codes.First(x => x.Description == DamageAmountType.High.DisplayDescription);

            low.Code = damageAmountTypes.Values.First(x => x.Value == DamageAmountType.Low.Description);
            medium.Code = damageAmountTypes.Values.First(x => x.Value == DamageAmountType.Medium.Description);
            high.Code = damageAmountTypes.Values.First(x => x.Value == DamageAmountType.High.Description);

            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper SaveCaseConfiguration()
        {
            SubcutaneousEFilingConfigurationsControllerWrapper.SaveEFilingConfiguration(_model.EFilingConfig);
            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper CopyCaseConfiguration()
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

        public SubcutaneousCountyCaseConfigurationPageWrapper PasteCaseConfiguration(string expectedMessage = null, bool expectSuccess = true)
        {
            var request = new SelectedEFilingCodes
            {
                CountyId = _model.Id
            };
            _model.EFilingConfig = SubcutaneousEFilingConfigurationsControllerWrapper.PasteEFilingConfiguration(request, expectedMessage, expectSuccess);
            return this;
        }

        public SubcutaneousCountyCaseConfigurationPageWrapper Do(params Action<CountyModel>[] actions)
        {
            foreach (var action in actions)
            {
                action(_model);
            }

            return this;
        }

        public SubcutaneousCountyEditPageWrapper CloseCaseConfiguration() => new SubcutaneousCountyEditPageWrapper(_model);

        public SubcutaneousHomePageWrapper ReturnToHomePage() => Start.OnHomePage();
    }
}