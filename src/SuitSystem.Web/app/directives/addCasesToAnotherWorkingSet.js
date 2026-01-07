angular.module('directives.iMPACT')
    .controller('addCasesToAnotherWorkingSetCtrl', function ($scope, workingSetService, queryService, flash) {
        $scope.addCases = function (workingSet) {
            var data = workingSetService.getSelectedWorkingSetCases($scope);
            data.WorkingSetId = workingSet.Id;

            queryService.post($scope, '/WorkingSets/AddToWorkingSet', data).then(function (response) {
                flash.onEvent(response.Alert);
                angular.forEach($scope.item.Cases, function (suit) {
                    if (suit.Selected) {
                        if (system.utilities.isUndefinedOrNullOrEmpty(suit.WorkingSets)) {
                            suit.WorkingSets = [];
                        }
                        var foundItem = underscore.find(suit.WorkingSets, function (workingSetId) {
                            return workingSetId === workingSet.Id;
                        });
                        if (foundItem === undefined) {
                            suit.WorkingSets.push(workingSet.Value);
                        }
                    }
                });
            });
        };
    })
    .directive('addCasesToAnotherWorkingSet', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/addCasesToAnotherWorkingSet.tpl.html?' + window.impactVersion;
            },
            controller: 'addCasesToAnotherWorkingSetCtrl'
        }
    });