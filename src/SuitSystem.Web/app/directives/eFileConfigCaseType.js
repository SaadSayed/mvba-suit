angular.module('directives.iMPACT')
    .controller('eFileConfigCaseTypeCtrl', function ($rootScope, $scope, eFileConfigurationService) {
        $scope.clearOnSuitCaseTypeCodeChange = function () {
            $scope.item.ConfigChange = true;
            eFileConfigurationService.clearOnSuitCaseTypeCodeChange($scope.item);
        };

        $scope.clearOnTaxWarrantCaseTypeCodeChange = function () {
            $scope.item.ConfigChange = true;
            eFileConfigurationService.clearOnTaxWarrantCaseTypeCodeChange($scope.item);
        };

        $scope.hasCaseTypeError = function(property) {
            return eFileConfigurationService.hasError(property);
        };

        $scope.resetSuitCaseTypeCode = function () {
            $scope.item.CaseTypes.SuitCode.Code = eFileConfigurationService.resetCode();
            eFileConfigurationService.clearOnSuitCaseTypeCodeChange($scope.item);
        };

        $scope.resetTaxWarrantCaseTypeCode= function () {
            $scope.item.CaseTypes.TaxWarrantCode.Code = eFileConfigurationService.resetCode();
            eFileConfigurationService.clearOnTaxWarrantCaseTypeCodeChange($scope.item);
        };
    })
    .directive('eFileConfigCaseType', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel',
                edit: '=',
                canChangeLookupData: '=canChangeLookupData'
            },
            replace: true,
// ReSharper disable once UnusedParameter
            link: function (scope, elem) {
//                scope.edit
            },
            controller: 'eFileConfigCaseTypeCtrl',
            templateUrl: function () {
                return '/app/directives/partials/eFileConfigCaseType.tpl.html?' + window.impactVersion;
            }
        }
    });