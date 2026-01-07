angular.module('directives.iMPACT')
    .directive('addressDisplay', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                address: '=ngModel',
                label: '='
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/addressDisplay.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.showLabel = scope.label === undefined ? false : true;
            }
        }
    });