angular.module('directives.iMPACT')
    .directive('taxRecord', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel'
            },
            templateUrl: function () {
                return '/app/directives/partials/taxRecord.tpl.html?' + window.impactVersion;
            }
        }
    });