angular.module('directives.iMPACT')
    .controller('bankruptcyAttorneysCtrl', function ($scope, $rootScope, queryService, navigate, flash) {
        $scope.convertUncertainAttorneyToParticipant = function () {
            var data = {
                Id: $scope.item.Id
            };
            queryService.post2($scope, '/bankruptcyAttorneys/ConvertUncertainAttorneyToParticipant', data, function(response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.markUncertainAttorneyAsValid = function () {
            var data = {
                Id: $scope.item.Id
            };
            queryService.post2($scope, '/bankruptcyAttorneys/MarkUncertainAttorneyAsValid', data, function(response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };
    })
    .directive('bankruptcyAttorneys', function () {
        return {
            restrict: 'EA',
            scope: {
                bankruptcyCaseId: '=bankruptcyCaseId',
                item: '=ngModel'
            },
            replace: true,
            controller: 'bankruptcyAttorneysCtrl',
            templateUrl: function () {
                return '/app/directives/partials/bankruptcyAttorneys.tpl.html?' + window.impactVersion;
            }
        }
    });
