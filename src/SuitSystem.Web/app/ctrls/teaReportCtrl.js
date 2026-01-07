(function () {
    var teaReportEntry = function ($scope, $routeParams, editService, queryService, saveService, printService, mapper, flash) {
        $scope.showRowColumnTotals = false;
        $scope.errorRows = [10];

        editService.getItem($scope, '/TeaReport/Edit/' + $routeParams.id, 'Edit TEA Entry');

        $scope.getLength = function() {
            if ($scope.item === undefined) {
                return new Array(0);
            }
            return new Array($scope.item.Length);
        };

        $scope.changeSign = function(items) {
            angular.forEach(items, function(value, index) {
                items[index].Value = -1 * system.utilities.parseNumber(value.Value);
            });
        };

        $scope.changeMaintenanceCollectionSign = function() {
            $scope.changeSign($scope.item.MaintenanceCollections);
            $scope.item.TotalMaintenanceCollection = -1 * system.utilities.parseNumber($scope.item.TotalMaintenanceCollection);
        };

        $scope.changeDebtServiceCollectionSign = function() {
            $scope.changeSign($scope.item.DebtServiceCollections);
            $scope.item.TotalDebtServiceCollection = -1 * system.utilities.parseNumber($scope.item.TotalDebtServiceCollection);
        };

        $scope.changeAdjustmentSign = function() {
            $scope.changeSign($scope.item.Adjustments);
            $scope.item.TotalAdjustment = -1 * system.utilities.parseNumber($scope.item.TotalAdjustment);
        };

        $scope.UpdateRowColumnTotalsVisibility = function() {
            $scope.showRowColumnTotals = !$scope.showRowColumnTotals;
        };

        $scope.updateRowTotals = function(index) {
            if ($scope.item === undefined || $scope.item.BeginningBalances === undefined) {
                return;
            }
            var rowTotal = 0;
            if (index === 9) {
                rowTotal = system.utilities.parseNumber($scope.item.CurrentLevy);
            }
            else {
                rowTotal = system.utilities.parseNumber($scope.item.BeginningBalances[index].Value);
            }
            rowTotal = rowTotal - system.utilities.parseNumber($scope.item.MaintenanceCollections[index].Value) - system.utilities.parseNumber($scope.item.DebtServiceCollections[index].Value) + system.utilities.parseNumber($scope.item.Adjustments[index].Value);
            return rowTotal;
        };

        $scope.updateColumnTotals = function(array) {
            if ($scope.item !== undefined) {
                return system.utilities.parseSum(underscore.pluck(array, 'Value'));
            }
            return 0;
        };

         $scope.updateCurrentLevyColumnTotals = function(value) {
            if ($scope.item !== undefined) {
                return system.utilities.parseNumber(value);
            }
            return 0;
        };

        $scope.updateTotals = function() {
            if ($scope.item === undefined) {
                return '';
            }
            return system.utilities.parseNumber($scope.item.TotalBeginningBalance) + system.utilities.parseNumber($scope.item.TotalLevy) - system.utilities.parseNumber($scope.item.TotalMaintenanceCollection)
                - system.utilities.parseNumber($scope.item.TotalDebtServiceCollection) + system.utilities.parseNumber($scope.item.TotalAdjustment);
        };

        $scope.doesDifferenceExceedAcceptableError = function(sum, total) {
            var maxAcceptableError = 3;
            sum = system.utilities.parseNumber(sum);
            total = system.utilities.parseNumber(total);
            if (total > 0 && sum > 0) {
                return Math.abs(total - sum) > maxAcceptableError;
            }
            if (total < 0 && sum < 0) {
                return Math.abs(-total + sum) > maxAcceptableError;
            }
            return Math.abs(total + sum) > maxAcceptableError;
        };

        $scope.getTeaReportSummaryRequestData = function () {
            return {
                SchoolDistrict: $scope.item.SchoolDistrict,
                Year: $scope.item.Year
            };
        };

        $scope.downloadTeaSummaryReport = function() {
            printService.printItem($scope, '/TeaReport/GenerateSingleTeaSummaryReport', '/TeaReport/Download', $scope.getTeaReportSummaryRequestData());
        };

        $scope.enableOrDisable = function(url) {
            queryService.post($scope, url, $scope.getTeaReportSummaryRequestData()).then(function (response) {
                flash.onEvent(response.Alert);
                if (flash.isSuccess(response.Alert)) {
                    $scope.item.Inactive = response.Inactive;
                }
            });
        };

        $scope.disable = function() {
           $scope.enableOrDisable('/TeaReport/Disable');
        };

        $scope.enable = function() {
           $scope.enableOrDisable('/TeaReport/Enable');
        };

        $scope.save = function() {
            saveService.updateItem($scope, '/TeaReport/Save');
        };
    };

    var teaReport = function ($scope, queryService, listService, printService, mapper, flash, $route, title) {

        $scope.searchFilter = function (entry) {
            return listService.searchItem($scope, entry);
        };

        $scope.sort = {
            column: "SchoolDistrictName",
            descending: false
        };

        queryService.get($scope, '/TeaReport/New').then(function (response) {
            title.set('TEA Reporting');
            $scope.item = response;
        });

        $scope.downloadTeaSummaryReport = function() {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/TeaReport/GenerateTeaSummaryReport', '/TeaReport/Download', data);
        };

        $scope.downloadLevyCollectionReport = function() {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/TeaReport/GenerateTeaLevyCollectionReport', '/TeaReport/Download', data);
        };

        $scope.downloadDelinquentCollectionReport = function() {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/TeaReport/GenerateTeaDelinquentCollectionReport', '/TeaReport/Download', data);
        };

        $scope.downloadFirstYearCollectionReport = function() {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/TeaReport/GenerateTeaFirstYearCollectionReport', '/TeaReport/Download', data);
        };

        $scope.listErrors = function() {
            var data = mapper.formatServerSentData($scope.item);
            queryService.post($scope, '/TeaReport/ListErrors', data).then(function (response) {
                flash.onEvent(response.Alert);
                $scope.list = response.Items;
            });
        };

        $scope.reloadRoute = function() {
            $route.reload();
        };

        $scope.clearErrors = function() {
            $scope.list = [];
        };

        $scope.updateSchoolDistricts = function () {
            var data = mapper.formatServerSentData($scope.item);
            queryService.post($scope, '/TeaReport/LoadSchoolDistrictsForCounties', data).then(function (response) {
                flash.onError(response.Alert);
                $scope.item.SchoolDistrict = response;
            });
            $scope.clearErrors();
        };

        $scope.isValidYear = function() {
            return system.utilities.isUndefinedOrNullOrEmpty($scope.item) || system.utilities.isUndefinedOrNullOrEmpty($scope.item.Year)
                ? false
                : system.utilities.isNumber($scope.item.Year) && $scope.item.Year.toString().length === 4;
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('TeaReportCtrl', teaReport)
        .controller('TeaReportEntryCtrl', teaReportEntry);
})();