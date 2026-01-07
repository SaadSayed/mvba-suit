angular.module('directives.iMPACT')
    .directive('secondaryAttorney', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/secondaryAttorney.tpl.html?' + window.impactVersion;
            }
        }
    });