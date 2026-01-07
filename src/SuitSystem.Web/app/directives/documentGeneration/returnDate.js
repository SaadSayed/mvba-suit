angular.module('directives.iMPACT')
    .directive('returnDate', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/returnDate.tpl.html?' + window.impactVersion;
            }
        }
    });