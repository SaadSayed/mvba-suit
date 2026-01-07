angular.module('directives.iMPACT')
    .directive('credits', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/credits.tpl.html?' + window.impactVersion;
            }
        }
    });