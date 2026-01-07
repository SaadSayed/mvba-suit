angular.module('directives.iMPACT')
    .directive('certificateOfService', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/certificateOfService.tpl.html?' + window.impactVersion;
            }
        }
    });