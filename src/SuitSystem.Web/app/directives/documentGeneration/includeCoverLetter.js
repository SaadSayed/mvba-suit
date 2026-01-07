angular.module('directives.iMPACT')
    .directive('includeCoverLetter', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/includeCoverLetter.tpl.html?' + window.impactVersion;
            }
        }
    });