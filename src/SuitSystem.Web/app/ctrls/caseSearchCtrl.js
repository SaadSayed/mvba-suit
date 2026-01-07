(function () {
    var advancedSearch = function ($scope, mapper, printService, caseSearchService) {
        var title = 'Advanced Case Search';
        var homeUrl = '/Search/AdvancedHome';
        $scope.sortBy2 = [];
        $scope.sortBy3 = [];
        $scope.sortBy4 = [];
        $scope.sortBy5 = [];

        caseSearchService.reloadSearchPage($scope, title, homeUrl, "/Search/SearchCases");

        $scope.showJudgmentTypesBasedOnCaseStatus = function () {
            caseSearchService.showJudgmentTypesBasedOnCaseStatus($scope);
        };

        $scope.reset = function () {
            if ($scope.item.ReportType === 'CitationList') {
                caseSearchService.reloadSearchPage($scope, title, homeUrl, "/Search/SearchCitations");
            } else {
                caseSearchService.reloadSearchPage($scope, title, homeUrl, "/Search/SearchCases");
            }
        };

        $scope.generateAndDownloadSelectedExportCitationsToWord = function () {
            var data = mapper.formatServerSentData($scope.item);
            data.Cases = caseSearchService.getCheckedCases($scope).Cases;
            printService.printItem($scope, '/Search/GenerateSelectedCitationsSearchWordFile', '/Search/DownloadAdvancedCitationSearchWordFile', data);
        };

        $scope.generateAndDownloadSelectedExportCasesToWord = function () {
            var data = mapper.formatServerSentData($scope.item);
            data.Cases = caseSearchService.getCheckedCases($scope).Cases;
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchWordFile', '/Search/DownloadAdvancedCaseSearchWordFile', data);
        };

        $scope.generateAndDownloadSelectedExportCitationsToCsv = function () {
            var data = mapper.formatServerSentData($scope.item);
            data.Cases = caseSearchService.getCheckedCases($scope).Cases;
            printService.printItem($scope, '/Search/GenerateSelectedCitationsSearchCsvFile', '/Search/DownloadAdvancedCitationSearchCsvFile', data);
        };

        $scope.generateAndDownloadToWord = function () {
            if ($scope.item.ReportType === 'CitationList') {
                caseSearchService.generateAndDownloadExport($scope, '/Search/GenerateAdvancedCitationSearchWordFile', '/Search/DownloadAdvancedCitationSearchWordFile');
            } else {
                caseSearchService.generateAndDownloadExport($scope, '/Search/GenerateAdvancedCaseSearchWordFile', '/Search/DownloadAdvancedCaseSearchWordFile');
            }
        };

        $scope.generateAndDownloadSelectedToWord = function () {
            if ($scope.item.ReportType === 'CitationList') {
                $scope.generateAndDownloadSelectedExportCitationsToWord();
            } else {
                $scope.generateAndDownloadSelectedExportCasesToWord();
            }
        };

        $scope.generateAndDownloadLinePerCaseToCsv = function () {
            if ($scope.item.ReportType === 'CitationList') {
                caseSearchService.generateAndDownloadExport($scope, '/Search/GenerateAdvancedCitationSearchCsvFile', '/Search/DownloadAdvancedCitationSearchCsvFile');
            } else {
                caseSearchService.generateAndDownloadExport($scope, '/Search/GenerateAdvancedCaseSearchLinePerCaseCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerCaseCsvFile');
            }
        };

        $scope.generateAndDownloadLinePerAccountToCsv = function () {
            if ($scope.item.ReportType === 'CitationList') {
                caseSearchService.generateAndDownloadExport($scope, '/Search/GenerateAdvancedCitationSearchCsvFile', '/Search/DownloadAdvancedCitationSearchCsvFile');
            } else {
                caseSearchService.generateAndDownloadExport($scope, '/Search/GenerateAdvancedCaseSearchLinePerAccountCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerAccountCsvFile');
            }
        };

        $scope.generateAndDownloadSelectedLinePerCaseToCsv = function () {
            if ($scope.item.ReportType === 'CitationList') {
                $scope.generateAndDownloadSelectedExportCitationsToCsv();
            } else {
                caseSearchService.generateAndDownloadSelectedExport($scope, '/Search/GenerateSelectedCasesSearchLinePerCaseCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerCaseCsvFile');
            }
        };

        $scope.generateAndDownloadSelectedLinePerAccountToCsv = function () {
            if ($scope.item.ReportType === 'CitationList') {
                $scope.generateAndDownloadSelectedExportCitationsToCsv();
            } else {
                caseSearchService.generateAndDownloadSelectedExport($scope, '/Search/GenerateSelectedCasesSearchLinePerAccountCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerAccountCsvFile');
            }
        };

        $scope.updateParties = function() {
            caseSearchService.updateParties($scope);
        };

        $scope.search = function () {
            if ($scope.item.ReportType === 'CitationList') {
                $scope.pageUrl = "/Search/SearchCitations";
            } else {
                $scope.pageUrl = "/Search/SearchCases";
            }
            caseSearchService.advancedSearch($scope);
        };

        $scope.clearResults = function () {
            $scope.item.SortBy1 = null;
            $scope.resetSortBy2();
            caseSearchService.clearResults($scope);
            if ($scope.item.ReportType === 'CitationList') {
                $scope.pageUrl = "/Search/SearchCitations";
            } else {
                $scope.pageUrl = "/Search/SearchCases";
            }
        };

        $scope.showSearchAndDownloadButtons = function () {
            return caseSearchService.showSearchAndDownloadButtons($scope);
        };

        $scope.resetSortBy2 = function(list) {
            $scope.sortBy2 = list;
            $scope.item.SortBy2 = null;
            $scope.resetSortBy3(list);
        };

        $scope.resetSortBy3 = function(list) {
            $scope.sortBy3 = list;
            $scope.item.SortBy3 = null;
            $scope.resetSortBy4(list);
        };

        $scope.resetSortBy4 = function(list) {
            $scope.sortBy4 = list;
            $scope.item.SortBy4 = null;
            $scope.resetSortBy5(list);
        };

        $scope.resetSortBy5 = function(list) {
            $scope.sortBy5 = list;
            $scope.item.SortBy5 = null;
        };

        $scope.getSortByValues = function(selectedValue, existingList, order) {
            var list = {};
            if (order === 1) {
                list = underscore.reject(existingList, function (val) { return val.Key === selectedValue; });
                $scope.resetSortBy2(list);
            }
            if (order === 2) {
                list = underscore.reject(existingList, function(val) {return val.Key === selectedValue; });
                $scope.resetSortBy3(list);
            }
            if (order === 3) {
                list = underscore.reject(existingList, function(val) {return val.Key === selectedValue; });
                $scope.resetSortBy4(list);
            }
            if (order === 4) {
                list = underscore.reject(existingList, function(val) {return val.Key === selectedValue; });
                $scope.resetSortBy5(list);
            }
        };
    };

    var search = function ($scope, $routeParams, caseSearchService, printService, mapper) {
        var title = 'Case Search';
        var homeUrl = '/Search/Index';
        var searchUrl = '/Search/Search/';

        if (system.utilities.isNotUndefinedOrNullOrEmpty($routeParams.query)) {
            caseSearchService.loadQueryPage($scope, title, homeUrl, searchUrl, $routeParams.query);
        } else {
            caseSearchService.reloadSearchPage($scope, title, homeUrl, searchUrl);
        }

        $scope.generateAndDownloadSelectedExportCasesToWord = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.list,
                function (item) {
                    if (item.Selected) {
                        data.Cases.push(item.Id);
                    }
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchWordFile', '/Search/DownloadAdvancedCaseSearchWordFile', data);
        };

        $scope.generateAndDownloadToWord = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.list,
                function (item) {
                    data.Cases.push(item.Id);
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchWordFile', '/Search/DownloadAdvancedCaseSearchWordFile', data);
        };

        $scope.generateAndDownloadSelectedToWord = function () {
            $scope.generateAndDownloadSelectedExportCasesToWord();
        };

        $scope.generateAndDownloadToCsv = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true,
                Query: $scope.item.Query
            };
            angular.forEach($scope.list,
                function (item) {
                    data.Cases.push(item.Id);
                });
            printService.printItem($scope, '/Search/GenerateSuitKeywordSearchCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerCaseCsvFile', data);
        };

        $scope.generateAndDownloadSelectedToCsv = function () {
            var data = {
                Cases: [],
                IncludeAccountNumbers: true
            };
            angular.forEach($scope.list,
                function (item) {
                    if (item.Selected) {
                        data.Cases.push(item.Id);
                    }
                });
            printService.printItem($scope, '/Search/GenerateSelectedCasesSearchLinePerCaseCsvFile', '/Search/DownloadAdvancedCaseSearchLinePerCaseCsvFile', data);
        };

        $scope.search = function () {
            caseSearchService.search($scope);
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('AdvancedSearchCtrl', advancedSearch)
        .controller('CaseSearchCtrl', search);
})();