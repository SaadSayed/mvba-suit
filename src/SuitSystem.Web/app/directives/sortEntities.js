angular.module('directives.iMPACT')
    .controller('sortEntitiesCtrl', function ($scope, navigate, flash, queryService) {
        $scope.orderEntities = function() {
            if ($scope.sortOrder.SelectedKey === 'custom') {
                navigate.toUrl($scope.customSortUrl);
            } else {
                var data = {
                  Id: $scope.entityId,
                  SortOrder: $scope.sortOrder.SelectedKey
                };
                if (!(system.utilities.isUndefinedOrNullOrEmpty($scope.orderDirection) || system.utilities.isUndefinedOrNullOrEmpty($scope.orderDirection.SelectedKey))) {
                    data.OrderDirection = $scope.orderDirection.SelectedKey;
                }
                queryService.post2($scope, $scope.url, data, function(response) {
                    flash.onRedirect(response);
                    navigate.reload();
                });
            }
        }
    })
    .directive('sortEntities', function () {
        return {
            restrict: 'EA',
            scope: {
                sortOrder: '=?',
                url: '=?',
                customSortUrl: '=',
                orderDirection: '=?',
                entityId: '='
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/sortEntities.tpl.html?' + window.impactVersion;
            },
            controller: 'sortEntitiesCtrl'
        }
    });
