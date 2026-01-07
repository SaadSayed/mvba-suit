angular.module('directives.iMPACT')
    .controller('saleHistoryCtrl', function ($scope, saveService, queryService, flash, navigate) {
        $scope.addPriorSale = function() {
            var data = saveService.mapItem($scope.model);
            data.Validation = $scope.model.Validation;

            queryService.postWithValidation($scope, '/Tract/AddPriorSale', data, function(response) {
                flash.onRedirect(response.Alert);
                $scope.model = response;
                navigate.reload();
                system.utilities.closeModal("addPriorSaleModal");
            });
        };
    })
    .directive('saleHistory', function () {
        return {
            restrict: 'EA',
            scope: {
                model: '=ngModel',
                canAdd: '=canAdd'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/saleHistory.tpl.html?' + window.impactVersion;
            },
            controller: 'saleHistoryCtrl'
        }
    });