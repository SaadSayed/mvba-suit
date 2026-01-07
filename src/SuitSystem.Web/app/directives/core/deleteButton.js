angular.module('directives.iMPACT')
    .directive('deleteButton', function () {
        return {
            restrict: 'E',
            scope: {
                id: '=?',
                fn: '&fn',
                class: '=',
                entityName: '=',
                displayText: '=?',
                customConfirmMessage: '=?',
                buttonSize: '=?',
                selectedItems: '=?',
                buttonType: '=?'
            },
            templateUrl: 'directives/core/partials/deleteButton.tpl.html?' + window.impactVersion,
            link: function(scope) {
                if (system.utilities.isUndefinedOrNullOrEmpty(scope.id)) {
                    scope.id = 'btnDelete';
                }
                scope.body = "Are you sure you want to delete?";
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.entityName)) {
                    scope.body = "Are you sure you want to delete the " + scope.entityName + "?";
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
                if (scope.buttonType === 'remove') {
                    scope.icon = 'fa fa-minus-circle';
                } else if (system.utilities.isUndefinedOrNullOrEmpty(scope.buttonType)){
                    scope.icon = 'fa fa-trash-o';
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