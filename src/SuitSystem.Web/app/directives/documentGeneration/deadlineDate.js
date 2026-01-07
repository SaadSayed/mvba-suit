angular.module('directives.iMPACT')
    .directive('deadlineDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/deadlineDate.tpl.html?' + window.impactVersion;
            }
        }
    });