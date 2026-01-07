angular.module('directives.iMPACT')
    .directive('tractsFor', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/tractsFor.tpl.html?' + window.impactVersion;
            }
        }
    });