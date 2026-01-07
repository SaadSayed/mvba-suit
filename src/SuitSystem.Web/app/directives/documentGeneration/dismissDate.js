angular.module('directives.iMPACT')
    .directive('dismissDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/dismissDate.tpl.html?' + window.impactVersion;
            }
        }
    });