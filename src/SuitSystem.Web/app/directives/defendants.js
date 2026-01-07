angular.module('directives.iMPACT')
    .directive('defendants', function () {
        return {
            restrict: 'EA',
            scope: {
                caseId: '=caseId',
                items: '=ngModel',
                title: '=title',
                showButtons: '=?',
                entityId: '=',
                canAddAnswer: '=?',
                isCollapsed: '=?'
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/defendants.tpl.html?' + window.impactVersion;
            },
            link: function(scope) {
                scope.isCollapsed = system.utilities.isUndefinedOrNullOrEmpty(scope.isCollapsed) ? false : scope.isCollapsed;
            }
        };
    });
