angular.module('directives.iMPACT')
    .directive('archiveButton', function () {
        return {
            restrict: 'E',
            scope: {
                id: '=?',
                fn: '&fn',
                entityName: '=',
                displayText: '=?',
                customConfirmMessage: '=?',
                buttonSize: '=?',
                selectedItems: '=?'
            },
            templateUrl: 'directives/core/partials/archiveButton.tpl.html?' + window.impactVersion,
            link: function(scope) {
                if (system.utilities.isUndefinedOrNullOrEmpty(scope.id)) {
                    scope.id = 'btnDelete';
                }
                scope.body = "Are you sure you want to archive?";
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.entityName)) {
                    scope.body = "Are you sure you want to archive the " + scope.entityName + "?";
                }
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.customConfirmMessage)) {
                    scope.body = scope.customConfirmMessage;
                }
                if (system.utilities.isUndefinedOrNull(scope.selectedItems)) {
                    scope.selectedItems = false;
                }
                if (system.utilities.isUndefinedOrNull(scope.displayText)) {
                    scope.displayText = 'Delete';
                }

                scope.buttonStyle = '';
                if (scope.buttonSize === 'small') {
                    scope.buttonStyle = 'btn-sm';
                }
                if (scope.buttonSize === 'xs') {
                    scope.buttonStyle = 'btn-xs';
                }
                scope.delete = function() {
                    if (scope.fn !== undefined) {
                        scope.fn();
                    }
                };
            }
        };
    });