angular.module('directives.iMPACT')
    .directive('dismissEntities', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/dismissEntities.tpl.html?' + window.impactVersion;
            }
        }
    });