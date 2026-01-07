angular.module('directives.iMPACT')
    .directive('massMailStatisticPanel', function () {
        return {
            restrict: 'EA',
            scope: {
                tab: '=tab',
                title: '=title',
                stats: '=stats'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/massMailStatisticPanel.tpl.html?' + window.impactVersion;
            }
        }
    });