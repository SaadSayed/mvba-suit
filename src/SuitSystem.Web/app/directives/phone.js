angular.module('directives.iMPACT')
    .directive('phone', function () {
        return {
            restrict: 'E',
            scope: {
                item: '=ngModel',
                label: '=',
                prefix: '=',
                type: '='
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/phone.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.parsed_prefix = system.utilities.isUndefinedOrNullOrEmpty(scope.prefix) ? '' : scope.prefix + '_';
                scope.parsed_type = system.utilities.isUndefinedOrNullOrEmpty(scope.type) ? '' : scope.type + '_';
            }
        }
    });