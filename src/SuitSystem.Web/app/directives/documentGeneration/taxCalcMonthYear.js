angular.module('directives.iMPACT')
    .directive('taxCalcMonthYear', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/taxCalcMonthYear.tpl.html?' + window.impactVersion;
            }
        }
    });