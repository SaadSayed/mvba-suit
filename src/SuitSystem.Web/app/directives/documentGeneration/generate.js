angular.module('directives.iMPACT')
    .directive('generate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function() {
                return '/app/directives/documentGeneration/partials/generate.tpl.html?' + window.impactVersion;
            }
        };
    });