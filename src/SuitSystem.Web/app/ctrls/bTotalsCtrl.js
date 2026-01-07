(function() {
    var newBTotalsReport = function($scope, editService, queryService, printService) {
        editService.getItem($scope, '/BTotals/New', 'B-Totals Report');

        $scope.updateDataloadsAndSubjurisdictions = function () {
            $scope.updateDataloads();
            $scope.updateSubjurisdictions();
        };

        $scope.updateSubjurisdictions = function() {
            queryService.get($scope, '/BTotals/GetSubjurisdictionsForJurisdiction/' + $scope.item.Jurisdiction.Id).then(function(response) {
                $scope.item.Subjurisdictions = response;
            });
        };

        $scope.SelectedReportType = "jurisdiction";
        $scope.toggleReportType = function (selected) {
            $scope.SelectedReportType = selected;
        };

        $scope.allPropertyTypesAreSelected = function() {
            var selectedCount = 0;
            angular.forEach($scope.item.PropertyAccountTypes,
                function(p) {
                    if (p.Selected) {
                        selectedCount++;
                    }
                });
            return selectedCount === $scope.item.PropertyAccountTypes.length;
        };

        $scope.updateDataloads = function () {
            $scope.item.Dataload = undefined;
            var data = {
                Id: $scope.item.Jurisdiction.Id
            };
            queryService.post($scope, '/BTotals/GetBTotalsReportListForJurisdiction', data).then(function (response) {
                $scope.item.Dataloads = response;
            });
        };

        $scope.generateWord = function() {
            var data = {
                Jurisdiction: $scope.item.Jurisdiction,
                SelectedSubjurisdictions: $scope.item.Subjurisdictions.SelectedValues,
                SelectedReportType: $scope.SelectedReportType,
                PropertyAccountTypes: $scope.item.PropertyAccountTypes,
                ReportDownloadType: "docx",
                Dataload: $scope.item.Dataload
            };
            printService.printItem($scope, '/BTotals/Generate', '/BTotals/Download', data);
        };

        $scope.generateExcel = function() {
            var data = {
                Jurisdiction: $scope.item.Jurisdiction,
                SelectedSubjurisdictions: $scope.item.Subjurisdictions.SelectedValues,
                SelectedReportType: $scope.SelectedReportType,
                PropertyAccountTypes: $scope.item.PropertyAccountTypes,
                ReportDownloadType: "csv",
                Dataload: $scope.item.Dataload
            };
            printService.printItem($scope, '/BTotals/Generate', '/BTotals/Download', data);
        };

    };
    angular.module("iMPACT.Controllers")
        .controller("BTotalsCtrl", newBTotalsReport);
})();