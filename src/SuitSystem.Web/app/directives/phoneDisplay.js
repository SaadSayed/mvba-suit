angular.module('directives.iMPACT')
    .directive('phoneDisplay', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                phone: '=ngModel',
                label: '='
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/phoneDisplay.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.showLabel = scope.label === undefined ? false : true;
            }
        }
    });