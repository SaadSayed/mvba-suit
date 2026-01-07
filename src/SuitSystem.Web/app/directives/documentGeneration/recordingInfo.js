angular.module('directives.iMPACT')
    .directive('recordingInfo', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/recordingInfo.tpl.html?' + window.impactVersion;
            }
        }
    });