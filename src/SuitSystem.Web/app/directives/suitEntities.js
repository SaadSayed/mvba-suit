angular.module('directives.iMPACT')
    .directive('suitEntities', function () {
        return {
            restrict: 'EA',
            scope: {
                caseId: '=caseId',
                id: '=?',
                title: '=title',
                canAddNew: '=?',
                entity: '=entity',
                items: '=ngModel',
                isDeactivated: '=',
                isCollapsed: '=?'
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/suitEntities.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {
                scope.isCollapsed = system.utilities.isUndefinedOrNullOrEmpty(scope.isCollapsed) ? false : scope.isCollapsed;
            }
        };
    });
