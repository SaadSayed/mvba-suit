angular.module('directives.iMPACT')
    .directive('subjurisdictionListing', function () {
        return {
            restrict: 'EA',
            scope: {
                items: '=',
                key: '=',
                canChangeLookupData: '='
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/subjurisdictionListing.tpl.html?' + window.impactVersion;
            }
        }
    });
