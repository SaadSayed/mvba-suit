angular.module('directives.iMPACT')
    .directive('setDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/setDate.tpl.html?' + window.impactVersion;
            }
        }
    });