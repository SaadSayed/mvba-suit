angular.module('directives.iMPACT')
    .directive('saleDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/saleDate.tpl.html?' + window.impactVersion;
            }
        }
    });