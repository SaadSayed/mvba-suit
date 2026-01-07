angular.module('directives.iMPACT')
    .directive('statisticPanel', function () {
        return {
            restrict: 'EA',
            scope: {
                tab: '=tab',
                title: '=title',
                list: '=list'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/statisticPanel.tpl.html?' + window.impactVersion;
            }
        }
    });