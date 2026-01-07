(function () {
    var advancedSearch = function ($scope, bankruptcySearchService) {
        var title = 'Advanced Bankruptcy Search';
        var homeUrl = '/BankruptcySearch/AdvancedHome';
        var searchUrl = '/BankruptcySearch/AdvancedSearch/';

        bankruptcySearchService.reloadSearchPage($scope, title, homeUrl, searchUrl);

        $scope.reset = function () {
            bankruptcySearchService.reloadSearchPage($scope, title, homeUrl, searchUrl);
        };

        $scope.search = function () {
            bankruptcySearchService.advancedSearch($scope);
        };

        $scope.downloadAllBankruptcies = function () {
            bankruptcySearchService.downloadAllBankruptcies($scope, '/BankruptcySearch/GenerateAllAdvancedCasesSearchCsvFile', '/BankruptcySearch/DownloadAdvancedCaseSearchCsvFile');
        };

        $scope.downloadSelectedBankruptcies = function () {
            bankruptcySearchService.downloadSelectedBankruptcies($scope, '/BankruptcySearch/GenerateSelectedCasesSearchCsvFile', '/BankruptcySearch/DownloadAdvancedCaseSearchCsvFile');
        };

        $scope.getCheckedCases = function () {
            return bankruptcySearchService.getCheckedCases($scope);
        };

        $scope.clearResults = function () {
            bankruptcySearchService.clearResults($scope);
        };
    };

    var search = function ($scope, $routeParams, bankruptcySearchService) {
        var title = 'Bankruptcy Search';
        var homeUrl = '/BankruptcySearch/Home';
        var searchUrl = '/BankruptcySearch/Search/';

        if (system.utilities.isNotUndefinedOrNullOrEmpty($routeParams.query)) {
            bankruptcySearchService.loadQueryPage($scope, title, homeUrl, searchUrl, $routeParams.query);
        } else {
            bankruptcySearchService.reloadSearchPage($scope, title, homeUrl, searchUrl);
        }

        $scope.search = function () {
            bankruptcySearchService.search($scope);
        };

        $scope.downloadAllBankruptcies = function () {
            bankruptcySearchService.downloadAllBankruptcies($scope, '/BankruptcySearch/GenerateAllCasesSearchCsvFile', '/BankruptcySearch/DownloadAdvancedCaseSearchCsvFile');
        };

        $scope.downloadSelectedBankruptcies = function () {
            bankruptcySearchService.downloadSelectedBankruptcies($scope, '/BankruptcySearch/GenerateSelectedCasesSearchCsvFile', '/BankruptcySearch/DownloadAdvancedCaseSearchCsvFile');
        };

        $scope.getCheckedCases = function () {
            return bankruptcySearchService.getCheckedCases($scope);
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('AdvancedBankruptcySearchCtrl', advancedSearch)
        .controller('BankruptcySearchCtrl', search);
})();