angular.module('directives.iMPACT')
    .directive('clerkOrAttorneySignature', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/clerkOrAttorneySignature.tpl.html?' + window.impactVersion;
            }
        }
    });