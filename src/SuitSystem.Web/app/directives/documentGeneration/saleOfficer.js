angular.module('directives.iMPACT')
    .directive('saleOfficer', function () {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: function () {
                return '/app/directives/documentGeneration/partials/saleOfficer.tpl.html?' + window.impactVersion;
            }
        }
    });