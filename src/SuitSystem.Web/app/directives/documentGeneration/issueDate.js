angular.module('directives.iMPACT')
    .directive('issueDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/issueDate.tpl.html?' + window.impactVersion;
            }
        }
    });