angular.module('directives.iMPACT')
    .controller('removeTractCtrl', function ($scope, saveService, queryService, flash, navigate) {
        $scope.removeFromSale = function () {
            var data = {
                Id: $scope.item.Id,
                Reason: $scope.item.ReasonToRemoveTractFromSale.SelectedKey
            };
            var redirect = data.Reason === 'delete';
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.selectedTracts)) {
                data.ItemIds = $scope.selectedTracts;
                redirect = false;
            }
            if (redirect) {
                queryService.post2($scope, $scope.url, data, function (alert) {
                    flash.onRedirect(alert);
                    navigate.to('/sale/' + $scope.item.SaleId + '/edit');
                });
            } else {
                if (system.utilities.isUndefinedOrNullOrEmpty($scope.selectedTracts) && $scope.item.ReasonToRemoveTractFromSale.SelectedKey === 'withdraw') {
                    saveService.updateItemWithData($scope, $scope.url, data, function () {
                        $scope.item.IsWithdrawn = true;
                        system.utilities.closeModal('removeTract');
                    });
                } else {
                    saveService.updateItemWithDataAndReload($scope, $scope.url, data);
                }
            }
        };
    })
    .directive('removeTract', function () {
        return {
            restrict: 'E',
            scope: {
                item: '=ngModel',
                url: '=',
                selectedTracts: '='
            },
            replace: true,
            controller: 'removeTractCtrl',
            templateUrl: function () {
                return '/app/directives/partials/removeTract.tpl.html?' + window.impactVersion;
            }
        }
    });