angular.module('directives.iMPACT')
    .directive('propertyOwnerByJurisdiction', function () {
        return {
            restrict: 'EA',
            scope: {
                list: '=list'
            },
            templateUrl: function () {
                return '/app/directives/partials/propertyOwnerByJurisdiction.tpl.html?' + window.impactVersion;
            }
        }
    });