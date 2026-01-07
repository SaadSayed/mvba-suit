angular.module('directives.iMPACT')
    .directive('notary', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/notary.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.helperUrl = "/Counties/GetCounties";
            }
        }
    });