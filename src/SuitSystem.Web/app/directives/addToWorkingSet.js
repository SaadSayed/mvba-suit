angular.module('directives.iMPACT')
    .controller('addToWorkingSetCtrl', function ($scope, workingSetService) {
        $scope.addCasesToWorkingSet = function (workingSet) {
            workingSetService.addCasesToWorkingSet($scope, workingSet);
        };

        $scope.showWorkingSetInfo = function () {
            workingSetService.showWorkingSetInfo($scope);
        };
    })
    .directive('addToWorkingSet', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/addToWorkingSet.tpl.html?' + window.impactVersion;
            },
            controller: 'addToWorkingSetCtrl'
        }
    });