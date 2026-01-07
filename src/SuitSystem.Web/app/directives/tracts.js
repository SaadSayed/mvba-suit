angular.module('directives.iMPACT')
    .directive('tracts', function () {
        return {
            restrict: 'EA',
            scope: {
                caseId: '=caseId',
                items: '=ngModel',
                sortOrder: '=?',
                orderDirection: '=?',
                title: '=title',
                showButtons: '=?',
                entityId: '=',
                shouldUpdateTaxes: '=?',
                canAddNew: '=?',
                canUpdateTaxes: '=?',
                canMergeTaxes: '=?',
                isCollapsed: '=?'
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/tracts.tpl.html?' + window.impactVersion;
            },
            link: function(scope) {
                scope.isCollapsed = system.utilities.isUndefinedOrNullOrEmpty(scope.isCollapsed) ? false : scope.isCollapsed;
            }
        };
    });
