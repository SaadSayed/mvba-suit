angular.module('directives.iMPACT')
    .directive('seizureDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/seizureDate.tpl.html?' + window.impactVersion;
            }
        }
    });