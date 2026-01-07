angular.module('directives.iMPACT')
    .directive('bankruptcyEntities', function () {
        return {
            restrict: 'EA',
            scope: {
                bankruptcyCaseId: '=bankruptcyCaseId',
                id: '=?',
                title: '=title',
                canAddNew: '=?',
                showButtons: '=?',
                entity: '=entity',
                items: '=ngModel'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/bankruptcyEntities.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.isCollapsed = !scope.showButtons;
            }
        }
    });
