angular.module('directives.iMPACT')
    .directive('judgmentDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/judgmentDate.tpl.html?' + window.impactVersion;
            }
        }
    });