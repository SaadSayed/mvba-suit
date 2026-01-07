(function () {
    var summaryReport = function ($scope, queryService, printService, mapper) {
        $scope.controls = {};

        queryService.get($scope, '/SummaryReport/New').then(function (response) {
            $scope.item = response;
        });

        $scope.downloadSummaryReport = function() {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/SummaryReport/GenerateSummaryReport', '/SummaryReport/Download', data);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('SummaryReportCtrl', summaryReport);
})();