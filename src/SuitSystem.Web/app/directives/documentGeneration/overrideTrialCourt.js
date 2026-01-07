angular.module('directives.iMPACT')
    .directive('overrideTrialCourt', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/overrideTrialCourt.tpl.html?' + window.impactVersion;
            }
        }
    });