(function () {
    var holdReport = function ($scope, queryService, substantialListService, title, mapper, flash, printService) {
        $scope.controls = {};
        $scope.sortBy2 = [];
        $scope.sortBy3 = [];

        $scope.resetSortBy2 = function(list) {
            $scope.sortBy2 = list;
            $scope.item.SortBy2 = null;
            $scope.resetSortBy3(list);
        };

        $scope.resetSortBy3 = function(list) {
            $scope.sortBy3 = list;
            $scope.item.SortBy3 = null;
        };

        $scope.resetSortBy4 = function(list) {
            $scope.sortBy4 = list;
            $scope.item.SortBy4 = null;
        };

        $scope.getSortByValues = function(selectedValue, existingList, order) {
            var list = {};
            if (order === 1) {
                list = underscore.reject(existingList, function(val) {return val.Key === selectedValue; });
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
        };

        queryService.get($scope, '/Accounts/HoldReportIndex').then(function (response) {
            title.set('Hold Report');
            $scope.item = response;
            $scope.showIncludeAllHolds = false;
            $scope.showExcludeAllHolds = true;
            $scope.includeAllHolds();
            $scope.getSortByValues($scope.item.SortBy1.SelectedValue.Key, $scope.item.SortBy1.Values, 1);

            var results = system.utilities.updateBandRows($scope.item.Holds.length, 3);
            $scope.rows = results.rows;
            $scope.remaining = results.remaining;
            $scope.lastRow = results.lastRow;
        });

        $scope.pageUrl = "/Accounts/SearchHolds/";
        $scope.list = [];
        $scope.suitType = 'suit';

        $scope.searchAccounts = function () {
            var data = mapper.formatServerSentData($scope.item);
            $scope.$broadcast("search", data,  // see $scope.$on("search" in page.js
                function (response) {
                    if (response.Alert !== undefined && flash.isError(response.Alert)) {
                        flash.onEvent(response.Alert);
                        return;
                    }
                    $scope.list = response.List;
                    flash.clear();
                    $scope.$broadcast('un-check-select-all');
            });
        };

        $scope.downloadAccountHolds = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.downloadDocument($scope, '/Accounts/GenerateHoldReport', '/Accounts/DownloadHoldReport', data);
        };

        $scope.clearResults = function () {
            substantialListService.clearResults($scope);
        };

        $scope.isJurisdictionSelected = function() {
            return system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue.Key);
        };

        $scope.toggleHold = function (item) {
            var anyExcluded = false;
            var anyIncluded = false;

            item.Selected = !item.Selected;
            angular.forEach($scope.item.Holds,
                function (item) {
                    anyExcluded |= !item.Selected;
                    anyIncluded |= item.Selected;
                });

            $scope.showIncludeAllHolds = anyExcluded;
            $scope.showExcludeAllHolds = anyIncluded;
        };

        $scope.excludeAllHolds = function () {
            angular.forEach($scope.item.Holds, function (hold) {
                $scope.toggleHold(hold);
            });

            $scope.showExcludeAllHolds = false;
            $scope.showIncludeAllHolds = true;
        };

        $scope.includeAllHolds = function () {
            angular.forEach($scope.item.Holds, function (hold) {
                $scope.toggleHold(hold);
            });

            $scope.showExcludeAllHolds = true;
            $scope.showIncludeAllHolds = false;
        };

        $scope.getCheckedAccounts = function() {
            var data = {
                AccountHolds: []
            };
            $scope.list.filter(function (item) {
                if (item.Selected) {
                    var keyValue = {
                        EnterprisePropertyAccountId: item.EnterprisePropertyAccountId,
                        HoldKey: item.HoldKey
                    };
                    data.AccountHolds.push(keyValue);
                }
            });
            return data;
        };

        $scope.removeHolds = function () {
            queryService.post2($scope, '/Accounts/RemoveHoldsFromMultipleAccounts', $scope.getCheckedAccounts(), function() {
                system.utilities.closeModal('removeHolds');
            });
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('HoldReportCtrl', holdReport);
})();