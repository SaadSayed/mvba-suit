angular.module('directives.common')
    .directive('navigateModal', function ($window) {
        return {
            restrict: 'E',
            scope: {
                title: '@',
                body: '@',
                modalId: '=',
                href: '=',
                controls: '='
            },
            replace: true,
            templateUrl: 'directives/core/partials/modal.tpl.html?' + window.impactVersion,
            link: function (scope, elem) {
                if (system.utilities.isUndefinedOrNullOrEmpty(scope.title)) {
                    scope.title = 'Unsaved changes!';
                }
                if (system.utilities.isUndefinedOrNullOrEmpty(scope.body)) {
                    scope.body = 'You have unsaved changes on this page. Click Yes to leave the page and discard your changes or click No to stay on the page?';
                }
                scope.directiveControls = scope.controls || {};

                scope.continue = function () {
                    $window.location.href = scope.href;
                    elem.parents().find('.modal-backdrop').remove();
                };

                scope.cancelModal = function () {
                    elem.parents().find('.modal-backdrop').remove();
                };

// ReSharper disable once UnusedParameter
                scope.directiveControls.showModal = function (fn, message) {
                    var id = "#" + scope.modalId;
                    scope.confirmFn = fn;
                    angular.element(id).modal({
                        show: true
                    });
                };
            }
        }
    });