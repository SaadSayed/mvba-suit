angular.module('directives.common')
    .directive('modal', function () {
        return {
            restrict: 'E',
            scope: {
                title: '=',
                body: '=?',
                modalId: '=',
                confirmFn: '&',
                cancelFn: '&cancel',
                controls: '=',
                modalType: '=?',
                modalSize: '=?'
            },
            replace: true,
            templateUrl: 'directives/core/partials/modal.tpl.html?' + window.impactVersion,
            link: function (scope, elem) {
                scope.directiveControls = scope.controls || {};

                if (system.utilities.isUndefinedOrNullOrEmpty(scope.modalType)) {
                    scope.modalType = 'confirmation';
                }

                if (system.utilities.isUndefinedOrNullOrEmpty(scope.modalSize)) {
                    scope.size = '';
                } else if (scope.modalSize === 'lg') {
                    scope.size = 'modal-lg';
                } else if (scope.modalSize === 'sm') {
                    scope.size = 'modal-sm';
                }

                scope.continue = function () {
                    elem.parents().find('.modal-backdrop').remove();
                    scope.confirmFn();
                };

                scope.cancelModal = function () {
                    if (scope.cancelFn !== undefined) {
                        scope.cancelFn();
                    }
                };

                scope.setModal = function (message) {
                    if (message !== undefined) {
                        scope.body = message;
                    }
                    var id = "#" + scope.modalId;
                    angular.element(id).modal({
                        show: true
                    });
                };

                scope.directiveControls.showModal = function (fn, message) {
                    scope.confirmFn = fn;
                    scope.setModal(message);
                };

                scope.directiveControls.showModal = function (message) {
                    scope.setModal(message);
                };
            }
        }
    });