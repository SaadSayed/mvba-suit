angular.module('directives.iMPACT')
    .directive('collapse', function () {
        return {
            restrict: 'E',
            scope: {
                isCollapsed: '='
            },
            templateUrl: 'directives/core/partials/collapse.tpl.html?' + window.impactVersion
        }
    });