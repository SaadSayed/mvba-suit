(function () {
    var listEFileTexasFilings = function ($scope, title, queryService, fileUploadService, substantialListService, printService) {
        $scope.selectAllEFilings = false;
        $scope.list = [];
        $scope.pageUrl = "/EFileTexasFilings/Search/";
        title.set("eFiling Queue");

        $scope.index = function() {
            queryService.get($scope, "/EFileTexasFilings/Index/").then(function (response) {
                $scope.filter = response;
                $scope.FilingCount = response.MaxItems;
            });
        };

        $scope.index();

        $scope.updateCourtsForCounty = function () {
            var data = {
                SelectedCountyId: system.utilities.isUndefinedOrNullOrEmpty($scope.filter.FilingCounty.SelectedValue) ? 0 : $scope.filter.FilingCounty.SelectedValue.Id
            };
            queryService.post($scope, "/EFileTexasFilings/GetCourtsForCounty/", data).then(function (response) {
                $scope.filter.FilingCourt = response.CourtNumber;
            });
        };

        $scope.searchFilings = function () {
            $scope.list = [];
            var data = {
                SearchTerm: $scope.searchTerm,
                Filter: $scope.filter
            };
            $scope.$broadcast("search", data,  // see $scope.$on("search" in page.js
                function () {
                    $scope.selectAllEFilings = false;
            });
        };

        $scope.resetProcessing = function () {
            substantialListService.cancelDownload($scope);
        };

        $scope.downloadEfilingCsv = function (item) {
            var data = {
                Filter: $scope.filter,
                FilingCount: $scope.FilingCount
            };

            printService.downloadDocument($scope, '/EFileTexasFilings/GenerateEFilingCsv', '/EFileTexasFilings/DownloadEFilingCsv', data, function () {
                system.utilities.closeModal("setEfilingCount");
            });
        };

        $scope.downloadSelectedEfilingCsv = function (item) {
            var data = {
                Filter: $scope.filter,
                SelectedFilings: $scope.getCheckedFilings().FilingIds
            };
            printService.downloadDocument($scope, '/EFileTexasFilings/GenerateEFilingCsv', '/EFileTexasFilings/DownloadEFilingCsv', data, function () {
                system.utilities.closeModal("setEfilingCount");
            });
        };

        $scope.getCheckedFilings = function () {
            var data = {
                FilingIds: []
            };
            angular.forEach($scope.list,
                function (filing) {
                    if (filing.Selected) {
                        data.FilingIds.push(filing.FilingId);
                    }
                });

            return data;
        };

        $scope.downloadFile = function(item) {
            fileUploadService.downloadEFile($scope, item.DocumentId);
        };

        $scope.sortList = function (data, after) {
            data.SearchTerm = $scope.searchTerm;
            $scope.$broadcast("search", data, // see $scope.$on("search" in page.js
                function () {
                    after();
            });
        };

        $scope.resetFilters = function () {
            $scope.index();
            $scope.list = [];
            var data = {
                SearchTerm: $scope.searchTerm,
                Filter: $scope.filter
            };
            $scope.$broadcast("search", data, // see $scope.$on("search" in page.js
                function () {
                    $scope.searchFilings(); // have to call it again otherwise the ui doesn't update
            });
        };

        $scope.sort = {
            column: "StatusDate",
            descending: true
        };

        $scope.parseStatusDate = function (date) {
            return system.utilities.parseDate(date);
        };
    };
    angular.module("iMPACT.Controllers")
        .controller("EFileTexasFilingCtrl", listEFileTexasFilings);
})();