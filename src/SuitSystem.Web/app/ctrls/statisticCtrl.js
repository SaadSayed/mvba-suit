(function () {
    var statistics = function ($scope, queryService, printService, mapper, flash, title) {
        $scope.controls = {};

        queryService.get($scope, '/Statistics/New').then(function (response) {
            title.set('Statistics');
            $scope.item = response;
            $scope.systemType = 'suits';
        });

        $scope.displayStatisticsSummary = function () {
            var data = mapper.formatServerSentData($scope.item);
            queryService.post($scope, '/Statistics/DisplaySummary', data).then(function (response) {
                flash.clear();
                $scope.response = response;
                if (system.utilities.isNotUndefinedOrNullOrEmpty(response.Alert.Text)) {
                    flash.onEvent(response.Alert);
                }
            });
        };

        $scope.displayStatisticsDetails = function () {
            var data = mapper.formatServerSentData($scope.item);
            queryService.post($scope, '/Statistics/DisplayDetails', data).then(function (response) {
                flash.clear();
                $scope.response = response;
                if (system.utilities.isNotUndefinedOrNullOrEmpty(response.Alert.Text)) {
                    flash.onEvent(response.Alert);
                }
            });
        };

        $scope.downloadSuitSummary = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/Statistics/GenerateSuitSummaryStatistics', '/Statistics/Download', data);
        };

        $scope.downloadSuitDetails = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/Statistics/GenerateSuitDetailsStatistics', '/Statistics/Download', data);
        };

        $scope.downloadBankruptcySummary = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/Statistics/GenerateBankruptcySummaryStatistics', '/Statistics/Download', data);
        };

        $scope.downloadBankruptcyStatusDetails = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/Statistics/GenerateBankruptcyStatusStatistics', '/Statistics/Download', data);
        };

        $scope.downloadBankruptcyDocumentDetails = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/Statistics/GenerateBankruptcyDocumentStatistics', '/Statistics/Download', data);
        };

        $scope.downloadMassMailSummary = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/Statistics/GenerateMassMailSummaryStatistics', '/Statistics/Download', data);
        };

        $scope.downloadMassMailDetails = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/Statistics/GenerateMassMailDetailStatistics', '/Statistics/Download', data);
        };

        $scope.updateSystemType = function (systemType) {
            angular.forEach($scope.item.StatisticReportSystemTypes, function (value) {
                if (value.Key === systemType.Key) {
                    value.Selected = true;
                    $scope.systemType = value.Key;
                }
                else {
                    value.Selected = false;
                }
            });
        };

        $scope.updateSubjurisdictions = function () {
            var jurisdictions = $scope.item.Jurisdiction.SelectedValues;
            if ($scope.item.ShowSubjurisdictions) {
                if (jurisdictions.length === 0) {
                    $scope.item.ShowSubjurisdictions = false;
                    $scope.controls.showModal('Select exactly one Jurisdiction');
                }
                else if (jurisdictions.length === 1) {
                    $scope.item.ShowSubjurisdictions = true;
                    var data = {
                        Jurisdiction: $scope.item.Jurisdiction
                    };
                    queryService.post($scope, '/Statistics/LoadSubjurisdictionsForJurisdiction', data).then(function (response) {
                        flash.onError(response.Alert);
                        $scope.item.Subjurisdiction = response;
                    });
                }
                else {
                    $scope.item.ShowSubjurisdictions = false;
                    $scope.controls.showModal('The subjurisdiction report cannot be created for multiple jurisdictions.');
                }
            }
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('StatisticsCtrl', statistics);
})();