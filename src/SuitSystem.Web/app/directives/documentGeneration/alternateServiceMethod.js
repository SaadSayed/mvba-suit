angular.module('directives.iMPACT')
    .directive('alternateServiceMethod', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/alternateServiceMethod.tpl.html?' + window.impactVersion;
            }
        }
    });