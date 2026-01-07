angular.module('directives.iMPACT')
    .directive('collapseHorizontal', function () {
        return {
            restrict: 'E',
            scope: {
                isCollapsed: '='
            },
            templateUrl: 'directives/core/partials/collapseHorizontal.tpl.html?' + window.impactVersion
        }
    });