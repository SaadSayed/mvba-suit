angular.module('directives.iMPACT')
    .directive('signingAttorney', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/signingAttorney.tpl.html?' + window.impactVersion;
            }
        }
    });