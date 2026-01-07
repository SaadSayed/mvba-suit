angular.module('directives.iMPACT')
    .directive('signDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/signDate.tpl.html?' + window.impactVersion;
            }
        }
    });