angular.module('directives.iMPACT')
    .directive('defendantsFor', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/defendantsFor.tpl.html?' + window.impactVersion;
            }
        }
    });