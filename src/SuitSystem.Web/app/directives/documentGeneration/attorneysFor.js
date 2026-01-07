angular.module('directives.iMPACT')
    .directive('attorneysFor', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/attorneysFor.tpl.html?' + window.impactVersion;
            }
        }
    });