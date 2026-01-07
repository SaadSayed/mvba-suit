angular.module('directives.iMPACT')
    .directive('selectDefendantsAndAttorneys', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/selectDefendantsAndAttorneys.tpl.html?' + window.impactVersion;
            }
        }
    });