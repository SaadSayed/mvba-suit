angular.module('directives.iMPACT')
    .directive('bankruptcyTracts', function () {
        return {
            restrict: 'EA',
            scope: {
                caseId: '=caseId',
                items: '=ngModel',
                title: '=title',
                sortOrder: '=?',
                orderDirection: '=?',
                entityId: '=',
                showButtons: '=?'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/bankruptcyTracts.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.isCollapsed = !scope.showButtons;
            }
        };
    });
