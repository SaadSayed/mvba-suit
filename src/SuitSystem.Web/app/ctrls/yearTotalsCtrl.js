(function () {
    var newYearTotalsReportCtrl = function ($scope, editService, queryService, printService) {
        editService.getItem($scope, '/YearTotals/New', 'Year Totals Report');

        $scope.updateDataloadsAndSubjurisdictions = function () {
            $scope.updateDataloads();
            $scope.updateSubjurisdictions();
        };

        $scope.updateDataloads = function () {
            var data = {
                Id: $scope.item.Jurisdiction.Id
            };
            queryService.post($scope, '/YearTotals/GetDataloadsForJurisdiction', data).then(function (response) {
                $scope.item.Dataloads = response;
            });
        };

        $scope.updateSubjurisdictions = function () {
            var data = {
                Id: $scope.item.Jurisdiction.Id
            };
            queryService.post($scope, '/YearTotals/GetSubjurisdictionsForJurisdiction', data).then(function (response) {
                $scope.item.Subjurisdictions = response;
            });
        };

        $scope.SelectedReportType = "jurisdiction";
        $scope.toggleReportType = function (selected) {
            $scope.SelectedReportType = selected;
        };

        $scope.generate = function () {
            var data = {
                Jurisdiction: $scope.item.Jurisdiction,
                SelectedSubjurisdictions: $scope.item.Subjurisdictions.SelectedValues,
                SelectedReportType: $scope.SelectedReportType,
                Insolvent: $scope.item.Insolvent,
                PropertyAccountTypes: $scope.item.PropertyAccountTypes,
                Dataload: $scope.item.Dataload
            };
            printService.printItem($scope, '/YearTotals/Generate', '/YearTotals/Download', data);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('YearTotalsCtrl', newYearTotalsReportCtrl);
})();