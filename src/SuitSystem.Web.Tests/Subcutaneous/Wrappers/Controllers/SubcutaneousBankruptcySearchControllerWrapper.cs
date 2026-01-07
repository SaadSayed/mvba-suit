using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcySearchControllerWrapper
    {

        public static BankruptcyCaseSearchModel AdvancedHome()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchController, BankruptcyCaseSearchModel>(c => c.AdvancedHome());
            result.VerifySuccess();
            return result;
        }

        public static KeywordSearchModel Home()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchController, KeywordSearchModel>(c => c.Home());
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyCaseSearchResultsAngularModel AdvancedSearch(BankruptcyCaseSearchModel model, string errorMessage = null, bool expectSuccess = false)
        {
            var request = model.MapToRequest<AdvancedSearchBankruptciesAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchController, BankruptcyCaseSearchResultsAngularModel>(c => c.AdvancedSearch(request));
            result.VerifySuccess(errorMessage, expectSuccess);
            return result;
        }

        public static BankruptcyCaseSearchResultsAngularModel Search(SearchBankruptciesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchController, BankruptcyCaseSearchResultsAngularModel>(c => c.Search(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAllAdvancedCasesSearchCsvFile(BankruptcyCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateAllAdvancedBankruptcyCasesCsvFileAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchController, Alert>(c => c.GenerateAllAdvancedCasesSearchCsvFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAllCasesSearchCsvFile(GenerateAllBankruptcyCasesCsvFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchController, Alert>(c => c.GenerateAllCasesSearchCsvFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSelectedCasesSearchCsvFile(GenerateSelectedBankruptcyCasesCsvFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchController, Alert>(c => c.GenerateSelectedCasesSearchCsvFile(request));
            result.VerifySuccess();
            return result;
        }

    }
}
