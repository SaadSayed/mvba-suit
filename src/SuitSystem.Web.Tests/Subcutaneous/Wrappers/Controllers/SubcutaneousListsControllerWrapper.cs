using System.Collections.Generic;

using SuitSystem.Core.Models;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousListsControllerWrapper
    {

        public static ListModel GetStateListForCountry(string countryKey)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetStateListForCountry(countryKey));
            return result;
        }
        
        public static IList<string> GetCurrentUserActualPermissions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, StringListModel>(c => c.GetCurrentUserActualPermissions());
            return result.Values;
        }

        public static ListModel GetCurrentUserBatches()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCurrentUserBatches());
            return result;
        }

        public static IList<string> GetCurrentUserEffectivePermissions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, StringListModel>(c => c.GetCurrentUserEffectivePermissions());
            return result.Values;
        }

        public static StringListModel GetSaleSearchHelp()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, StringListModel>(c => c.GetSaleSearchHelp());
            return result;
        }

        public static StringListModel GetSettingSearchHelp()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, StringListModel>(c => c.GetSettingSearchHelp());
            return result;
        }

        public static ListModel GetSuitTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetSuitTypes());
            return result;
        }
        
        public static UserSettings GetCurrentUserSettings()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseModel<UserSettings>>(c => c.GetCurrentUserSettings());
            return result.Item;
        }

        public static SystemSettings GetSystemSettings()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, SystemSettings>(c => c.GetSystemSettings());
            return result;
        }

        public static ListModel GetCurrentUserWorkingSets()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCurrentUserWorkingSets());
            return result;
        }

        public static ListModel GetCounties()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCounties());
            return result;
        }

        public static ListModel GetCourtTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCourtTypes());
            return result;
        }

        public static ListModel GetCountiesThatHaveCourts()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCountiesThatHaveCourts());
            return result;
        }

        public static ListModel GetSettingLocationTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetSettingLocationTypes());
            return result;
        }

        public static ListModel GetSettingTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetSettingTypes());
            return result;
        }

        public static ListModel GetWorkingSetTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetWorkingSetTypes());
            return result;
        }
        
        public static ListModel GetCourtsForCounty(GetCourtsForCountyListModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCourtsForCounty(request));
            return result;
        }

        public static SemanticDropDownListModel GetClerkTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, SemanticDropDownListModel>(c => c.GetClerkTypes());
            return result;
        }

        public static IList<ListItem> GetCourtesyTitleTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCourtesyTitleTypes());
            return result.Values;
        }

        public static ListModel GetCoPlaintiffTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetCoPlaintiffTypes());
            return result;
        }

        public static IList<KeyAndDescriptionReactModel> GetDefendantCapacities()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetDefendantCapacities());
            return result.Items;
        }

        public static IList<SecretaryOfStateReactModel> GetSecretaryOfStateTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<SecretaryOfStateReactModel>>(c => c.GetSecretaryOfStateTypes());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetBusinessStatusTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetBusinessStatusTypes());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetDefendantTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetDefendantTypes());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetServiceTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetServiceTypes());
            return result.Items;
        }

        public static ListModel GetHolds()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetHolds());
            return result;
        }

        public static ListModel GetMassMailRunTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetMassMailRunTypes());
            return result;
        }

        public static ListModel GetMassMailTaxTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetMassMailTaxTypes());
            return result;
        }

        public static ListModel GetPropertyTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetPropertyTypes());
            return result;
        }

        public static IList<ReactSubjurisdictionListModel> GetSubjurisdictionsForJurisdiction(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ReactSubjurisdictionListModel>>(c => c.GetSubjurisdictionsForJurisdiction(id));
            result.VerifySuccess();
            return result.Items;
        }

        public static ListModel GetTaxYearFilterTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetTaxYearFilterTypes());
            return result;
        }

        public static ListModel GetLetterPhoneNumberTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetLetterPhoneNumberTypes());
            return result;
        }

        public static IList<KeyAndDescriptionReactModel> GetGenders()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetGenders());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetOffices()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetOffices());
            return result.Items;
        }

        public static ListModel GetOfficeTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetOfficeTypes());
            return result;
        }
        
        public static ListModel GetWorkOrderStatuses()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetWorkOrderStatuses());
            return result;
        }
        
        public static IList<ListItem> GetDataloadsForJurisdiction(string jurisdictionKey)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetDataloadsForJurisdiction(jurisdictionKey));
            return result.Items;
        }

        public static ListModel GetScheduleDisplayTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetScheduleDisplayTypes());
            return result;
        }


        public static ListModel GetBankruptcyCourtDistrictsForState(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetBankruptcyCourtDistrictsForState(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }


        public static ListModel GetBankruptcyCourtDivisionsForStateAndDistrict(GetBankruptcyCourtDivisionsForStateAndDistrictReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetBankruptcyCourtDivisionsForStateAndDistrict(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }


        public static IList<ListItem> GetBankruptcyChapterTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetBankruptcyChapterTypes());
            result.VerifySuccess();
            return result.Values;
        }

        public static IList<ListItem> GetBankruptcyStatusTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetBankruptcyStatusTypes());
            result.VerifySuccess();
            return result.Values;
        }

        public static IList<KeyAndDescriptionReactModel> GetJurisdictions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetJurisdictions());
            result.VerifySuccess();
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetBankruptcyFileTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetBankruptcyFileTypes());
            result.VerifySuccess();
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetBankruptcyAssetTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetBankruptcyAssetTypes());
            result.VerifySuccess();
            return result.Items;
        }
        
        public static ListModel GetMassMailFileFormats()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ListModel>(c => c.GetMassMailFileFormats());
            result.VerifySuccess();
            return result;
        }
        
        public static IList<ReactListItem> GetEFileTexasFilingTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ReactListItem>>(c => c.GetEFileTexasFilingTypes());
            result.VerifySuccess();
            return result.Items;
        }
        
        public static IList<ListItem> GetServiceOfficers()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetServiceOfficers());
            result.VerifySuccess();
            return result.Items;
        }
        
        public static IList<ListItem> GetEFilingApiOptions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetEFilingApiOptions());
            result.VerifySuccess();
            return result.Items;
        }

        public static IList<ListItem> GetEFileTexasPaymentAccounts()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetEFileTexasPaymentAccounts());
            result.VerifySuccess();
            return result.Items;
        }
        
        public static IList<ListItem> GetInterestCalcTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetInterestCalcTypes());
            result.VerifySuccess();
            return result.Items;
        }
        
        public static IList<ListItem> GetCountries()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetCountries());
            result.VerifySuccess();
            return result.Items;
        }
        
        public static IList<ListItem> GetServicePartyTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetServicePartyTypes());
            result.VerifySuccess();
            return result.Items;
        }

        public static IList<ListItem> GetLawOfficerTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<ListItem>>(c => c.GetLawOfficerTypes());
            result.VerifySuccess();
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetTaxCalculationRoundingTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetTaxCalculationRoundingTypes());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetJurisdictionEntityTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetJurisdictionEntityTypes());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetPaymentAddressTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetPaymentAddressTypes());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetBaseTaxTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetBaseTaxTypes());
            return result.Items;
        }

        public static IList<KeyAndDescriptionReactModel> GetClientSoftwareTypes()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ListsController, ReactResponseListModel<KeyAndDescriptionReactModel>>(c => c.GetClientSoftwareTypes());
            return result.Items;
        }

    }
}
