angular.module('directives.iMPACT')
    .directive('docGenResults', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/docGenResults.tpl.html?' + window.impactVersion;
            }
        }
    });