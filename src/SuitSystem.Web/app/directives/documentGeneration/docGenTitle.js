angular.module('directives.iMPACT')
    .directive('docGenTitle', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/docGenTitle.tpl.html?' + window.impactVersion;
            }
        }
    });