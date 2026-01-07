using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSearchControllerWrapper
    {

        public static KeywordSearchModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, KeywordSearchModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseSearchModel AdvancedHome()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, SuitCaseSearchModel>(c => c.AdvancedHome());
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseSearchResultsModel Search(SearchSuitCases.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, SuitCaseSearchResultsModel>(c => c.Search(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAdvancedCitationSearchCsvFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateAllAdvancedSuitCaseCitationsCsvFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateAdvancedCitationSearchCsvFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAdvancedCitationSearchWordFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateAllAdvancedSuitCitationsWordFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateAdvancedCitationSearchWordFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAdvancedCaseSearchLinePerCaseCsvFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateAllAdvancedSuitCasesLinePerCaseCsvFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateAdvancedCaseSearchLinePerCaseCsvFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAdvancedCaseSearchLinePerAccountCsvFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateAllAdvancedSuitCasesLinePerAccountCsvFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateAdvancedCaseSearchLinePerAccountCsvFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAdvancedCaseSearchWordFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateAllAdvancedSuitCasesWordFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateAdvancedCaseSearchWordFile(request));
            return result;
        }

        public static Alert GenerateSelectedCasesSearchLinePerCaseCsvFile(GenerateSelectedSuitCaseLinePerCaseCsvFile.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateSelectedCasesSearchLinePerCaseCsvFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSelectedCasesSearchWordFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateSelectedSuitCaseWordFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateSelectedCasesSearchWordFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSelectedCitationsSearchWordFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateSelectedSuitCitationsWordFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateSelectedCitationsSearchWordFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSelectedCitationsSearchCsvFile(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<GenerateSelectedSuitCitationsCsvFile.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateSelectedCitationsSearchCsvFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdatePartiesForSelectedCases(UpdatePartiesForSelectedSuitCases.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.UpdatePartiesForSelectedCases(request));
            result.VerifySuccess();
            return result;
        }


        public static SuitCaseSearchResultsModel SearchCases(SuitCaseSearchModel model)
        {
            var request = model.MapToRequest<AdvancedSearchSuitCases.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, SuitCaseSearchResultsModel>(c => c.SearchCases(request));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseSearchResultsModel SearchCitations(SuitCaseSearchModel model)
        {
            model.ReportType = nameof(SuitCaseSearchModel.CitationList);
            var request = model.MapToRequest<SearchSuitCaseDefendantCitations.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, SuitCaseSearchResultsModel>(c => c.SearchCitations(request));
            result.VerifySuccess();
            return result;
        }


        public static Alert GenerateSelectedCasesSearchLinePerAccountCsvFile(GenerateSelectedSuitCaseLinePerAccountCsvFile.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateSelectedCasesSearchLinePerAccountCsvFile(request));
            result.VerifySuccess();
            return result;
        }


        public static Alert GenerateSuitKeywordSearchCsvFile(GenerateSuitKeywordSearchCsvFile.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SearchController, Alert>(c => c.GenerateSuitKeywordSearchCsvFile(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}
