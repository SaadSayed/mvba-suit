angular.module('directives.iMPACT')
    .directive('selectReasonsToRetain', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/selectReasonsToRetain.tpl.html?' + window.impactVersion;
            }
        }
    });