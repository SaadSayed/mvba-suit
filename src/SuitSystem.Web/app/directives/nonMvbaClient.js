angular.module('directives.iMPACT')
    .controller('nonMvbaClientCtrl', function ($scope, editService, saveService, queryService, flash, navigate) {
        $scope.edit = false;

        $scope.editForm = function () {
            $scope.edit = true;
            angular.element('#collapseMobileHomeLien').collapse('show');
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.addIntervenorTaxes = function() {
            var data = saveService.mapItem($scope.model);
            data.Validation = $scope.model.Validation;

            queryService.postWithValidation($scope, '/Tract/AddNonMvbaClientTaxes', $scope.model, function(response) {
                flash.onEvent(response.Alert);
                $scope.model = response;
                system.utilities.closeModal("addIntervenorTaxesModal");
            });
        };

        $scope.deleteNonMvbaClient = function(nonMvbaClient) {
            var data = {
                Id: nonMvbaClient.Id
            };
            queryService.post2($scope, '/Tract/DeleteNonMvbaClient', data, function(response) {
                flash.onEvent(response.Alert);
                $scope.model = response;
            });
        };
    })
    .directive('nonMvbaClient', function () {
        return {
            restrict: 'EA',
            scope: {
                model: '=ngModel',
                canEdit: '=canEdit'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/nonMvbaClient.tpl.html?' + window.impactVersion;
            },
            controller: 'nonMvbaClientCtrl'
        }
    });