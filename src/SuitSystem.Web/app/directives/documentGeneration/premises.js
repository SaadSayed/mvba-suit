angular.module('directives.iMPACT')
    .directive('premises', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/premises.tpl.html?' + window.impactVersion;
            }
        }
    });