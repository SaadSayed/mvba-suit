angular.module('directives.iMPACT')
    .directive('btn', ['sanitize', 'ajax', function (sanitize, ajax) {
        return {
            restrict: 'E',
            scope: {
                displayText: '=?',
                class: '=',
                id: '=?',
                fn: '&fn',
                buttonType: '=?',
                buttonSize: '=?',
                disableOnClick: '=?',
                link: '=?',
                tabindex: '=?',
                controls: '=',
                modalTarget: '=?',
                onOpenFn: '&onOpenFn',
                selectedItems: '=?'
            },
            templateUrl: 'directives/core/partials/btn.tpl.html?' + window.impactVersion,
            link: function (scope, ele) {
                scope.clicked = false;
                scope.fun = function () {
                    if (scope.clicked) {
                        return;
                    }
                    scope.clicked = true;
                    setTimeout(function(){ scope.clicked = false; }, 1000);
                    scope.fn();
                };
                scope.directiveControls = scope.controls || {};
                scope.hasId = !system.utilities.isUndefinedOrNullOrEmpty(scope.id);
                scope.hasModal = !system.utilities.isUndefinedOrNullOrEmpty(scope.modalTarget);
                scope.iconBeforeText = true;
                scope.displayText2 = scope.displayText;
                scope.disableOnClick = !system.utilities.isUndefinedOrNullOrEmpty(scope.disableOnClick) ? scope.disableOnClick : true;
                
                if (!system.utilities.isUndefinedOrNull(scope.link)) {
                    scope.link = sanitize(scope.link);
                    scope.$watch('link',
                        function() {
                            scope.link = sanitize(scope.link);
                        });
                    scope.$watch('displayText',
                        function() {
                            if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.displayText)) {
                                scope.displayText2 = sanitize(scope.displayText);
                            }
                        });
                    scope.isLink = true;
                } else {
                    scope.isLink = false;
                }

                if (system.utilities.isUndefinedOrNull(scope.selectedItems)) {
                    scope.selectedItems = false;
                }

                if (scope.buttonType === 'add') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Add';
                    }
                    scope.icon = 'fa fa-plus';
                }
                if (scope.buttonType === "search") {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = "search";
                    }
                    scope.icon = 'fa fa-search';
                } else if (scope.buttonType === 'download') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Download';
                    }
                    scope.icon = 'fa fa-download';
                } else if (scope.buttonType === 'save') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Save';
                    }
                    scope.icon = 'fa fa-save';
                } else if (scope.buttonType === 'edit') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Edit';
                    }
                    scope.icon = 'fa fa-edit';
                } else if (scope.buttonType === 'new') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'New';
                    }
                    scope.icon = 'fa fa-plus';
                    if (!scope.hasId) {
                        scope.id = 'lnkAddNew';
                        scope.hasId = true;
                    }
                } else if (scope.buttonType === 'list') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'List';
                    }
                    scope.icon = 'fa fa-list';
                } else if (scope.buttonType === 'close') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Close';
                    }
                    scope.icon = 'fa fa-times';
                } else if (scope.buttonType === 'clear') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Reset';
                    }
                    scope.icon = 'fa fa-eraser';
                } else if (scope.buttonType === 'copy') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Copy';
                    }
                    scope.icon = 'fa fa-files-o';
                } else if (scope.buttonType === 'paste') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Paste';
                    }
                    scope.icon = 'fa fa-clipboard';
                } else if (scope.buttonType === 'filter') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Filter';
                    }
                    scope.icon = 'fa fa-filter';
                } else if (scope.buttonType === 'disable') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Disable';
                    }
                    scope.icon = 'fa fa-minus-circle';
                } else if (scope.buttonType === 'enable') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Enable';
                    }
                    scope.icon = 'fa fa-check-circle';
                } else if (scope.buttonType === 'calculate') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Calculate';
                    }
                    scope.icon = 'fa fa-calculator';
                } else if (scope.buttonType === 'previous') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Previous';
                    }
                    scope.displayText2 = system.utilities.trimLength(scope.displayText2);
                    scope.icon = 'fa fa-angle-double-left';
                } else if (scope.buttonType === 'next') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Next';
                    }
                    scope.displayText2 = system.utilities.trimLength(scope.displayText2);
                    scope.iconBeforeText = false;
                    scope.icon = 'fa fa-angle-double-right';
                } else if (scope.buttonType === 'back') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Back';
                    }
                    scope.icon = 'fa fa-reply';
                } else if (scope.buttonType === 'deactivate') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Deactivate';
                    }
                    scope.icon = 'fa fa-toggle-off';
                } else if (scope.buttonType === 'reactivate') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Reactivate';
                    }
                    scope.icon = 'fa fa-toggle-on';
                } else if (scope.buttonType === 'assign') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Assign';
                    }
                    scope.icon = 'fa fa-user-plus';
                } else if (scope.buttonType === 'share') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Share';
                    }
                    scope.icon = 'fa fa-user-times';
                } else if (scope.buttonType === 'delete') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Delete';
                    }
                    scope.icon = 'fa fa-trash-o';
                } else if (scope.buttonType === 'upload') {
                    if (system.utilities.isUndefinedOrNull(scope.displayText2)) {
                        scope.displayText2 = 'Upload';
                    }
                    scope.icon = 'fa fa-upload';
                } else {
                    scope.icon = '';
                }

                scope.buttonStyle = '';
                if (scope.buttonSize === 'small') {
                    scope.buttonStyle = 'btn-sm';
                }
                if (scope.buttonSize === 'xs') {
                    scope.buttonStyle = 'btn-xs';
                }
                if (scope.buttonSize === 'large') {
                    scope.buttonStyle = 'btn-lg';
                }


                scope.modal = undefined;
                if (scope.hasModal) {
                    scope.modal = 'modal';
                    angular.element(ele).click(function() {
                        var id = "#" + scope.modalTarget;
                        $(id).modal('show');
                        if (scope.onOpenFn !== undefined) {
                            $(id).on('shown.bs.modal',
                                function(e) {
                                    scope.onOpenFn();
                                    scope.$apply();
                                });
                        }
                    });

                    scope.directiveControls.closeModal = function() {
                        var id = "#" + scope.modalTarget;
                        angular.element(id).modal('hide');
                    };
                }
            }
        };
    }]);