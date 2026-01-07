angular.module('directives.iMPACT')
    .directive('letterDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/letterDate.tpl.html?' + window.impactVersion;
            }
        }
    });