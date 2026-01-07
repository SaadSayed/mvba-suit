(function () {
    var newYearTotalsReportCtrl = function ($scope, editService, queryService, printService) {
        editService.getItem($scope, '/Trends/New', 'Trends Report');

        $scope.generateCsv = function () {
            var data = {
                Jurisdiction: $scope.item.Jurisdiction
            };
            printService.printItem($scope, '/Trends/GenerateCsv', '/Trends/DownloadCsv', data);
        };
        $scope.generateWord = function () {
            var data = {
                Jurisdiction: $scope.item.Jurisdiction
            };
            printService.printItem($scope, '/Trends/GenerateWord', '/Trends/DownloadWord', data);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('TrendsCtrl', newYearTotalsReportCtrl);
})();