angular.module('directives.iMPACT')
    .controller('addToBatchCtrl', function ($scope, substantialListService) {

        $scope.showBatchInfo = function () {
            substantialListService.showBatchInfo($scope);
        };

        $scope.addAccountsToBatch = function (batch) {
            substantialListService.addAccountsToBatch($scope, batch);
        };
    })
    .directive('addToBatch', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/addToBatch.tpl.html?' + window.impactVersion;
            },
            controller: 'addToBatchCtrl'
        };
    });