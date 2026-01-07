angular.module('directives.iMPACT')
    .directive('bankruptcyAddress', function () {
        return {
            restrict: 'E',
            scope: {
                item: '=ngModel'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/bankruptcyAddress.tpl.html?' + window.impactVersion;
            }
        }
    });
