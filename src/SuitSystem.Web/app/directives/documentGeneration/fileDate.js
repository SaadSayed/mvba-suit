angular.module('directives.iMPACT')
    .directive('fileDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/fileDate.tpl.html?' + window.impactVersion;
            }
        }
    });