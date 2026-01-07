angular.module('directives.iMPACT')
    .directive('includeAccountNumbers', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/includeAccountNumbers.tpl.html?' + window.impactVersion;
            }
        }
    });