(function () {
    var duplicateSuits = function ($scope, editService) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/DuplicateSuits', 'Duplicate Suits', function(response) {
            if (response.List.length === 0) {
                $scope.isDuplicateSuitsPage = false;
            }
        });

        $scope.downloadDuplicateSuits = function () {
            $scope.response = null;
            window.open("/DashBoard/DownloadDuplicateSuits", "_self");
        };
    };

    var missingCountySuits = function ($scope, editService) {
        $scope.isMissingCountySuitsPage = true;
        editService.getItem($scope, '/DashBoard/SuitsMissingFilingCounty', 'Suits Missing Filing County', function(response) {
            if (response.List.length === 0) {
                $scope.isMissingCountySuitsPage = false;
            }
        });

        $scope.downloadSuitsMissingFilingCounty = function () {
            $scope.response = null;
            window.open("/DashBoard/DownloadSuitsMissingFilingCounty", "_self");
        };
    };

    var insolventTaxRecordReport = function ($scope, editService) {
        $scope.isDownloadInsolventTaxRecordsPage = true;
        editService.getItem($scope, '/DashBoard/GenerateInsolventTaxRecordReport', 'Insolvent Tax Records', function(response) {
        });

        $scope.downloadInsolventTaxRecordReport = function () {
            $scope.response = null;
            window.open("/DashBoard/DownloadInsolventTaxRecordReport", "_self");
        };
    };


    angular.module('iMPACT.Controllers')
        .controller('DuplicateSuitsCtrl', duplicateSuits)
        .controller('MissingCountySuitsCtrl', missingCountySuits)
        .controller('InsolventTaxRecordsReportCtrl', insolventTaxRecordReport)
        ;
})();