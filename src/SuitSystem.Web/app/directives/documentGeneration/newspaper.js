angular.module('directives.iMPACT')
    .directive('newspaper', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/newspaper.tpl.html?' + window.impactVersion;
            }
        }
    });