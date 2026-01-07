angular.module('directives.iMPACT')
    .directive('calculationData', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/calculationData.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.isCalculationCollapsed = false;

                scope.edit_calculation_data = scope.is_new;
                scope.editCalculationForm = function () {
                    scope.edit_calculation_data = true;
                };

                scope.closeCalculationForm = function () {
                    scope.edit_calculation_data = false;
                };
            }
        }
    });
