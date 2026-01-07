angular.module('directives.iMPACT')
    .controller('eFileConfigDamageTypeCtrl', function ($scope, eFileConfigurationService) {
        $scope.hasDamageTypeError = function(property) {
            return eFileConfigurationService.hasError(property);
        };

        $scope.resetRemedyTypeCode = function () {
            $scope.item.RemedyType.Code = eFileConfigurationService.resetCode();
        };

        $scope.resetDamageAmountTypeCode = function (item) {
            item.Code = eFileConfigurationService.resetCode();
        };

        $scope.damageTypeCodeChange = function() {
            $scope.item.ConfigChange = true;
        };
    })
    .directive('eFileConfigDamageType', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel',
                edit: '=',
                canChangeLookupData: '=canChangeLookupData'
            },
            replace: true,
            controller: 'eFileConfigDamageTypeCtrl',
            templateUrl: function () {
                return '/app/directives/partials/eFileConfigDamageType.tpl.html?' + window.impactVersion;
            }
        }
    });