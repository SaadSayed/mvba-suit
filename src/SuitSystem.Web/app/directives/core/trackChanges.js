angular.module('directives.iMPACT')
    .directive('trackChanges', ['mapper', '$window', function (mapper, $window) {
        return {
            restrict: 'E',
            scope: {
                item: '=',
                except: '=',
                target: '=?',
                controls: '='
            },
            templateUrl: 'directives/core/partials/trackChanges.tpl.html?' + window.impactVersion,
            link: function(scope) {
                scope.trackerControls = scope.controls || {};
                scope.href = '';
                var newItem;
                var element;

                scope.trackerControls.resetTracker = function() {
                    scope.originalItem = newItem;
                    scope.track();
                };

                scope.continue = function() {
                    if (system.utilities.isUndefinedOrNullOrEmpty(scope.href)) {
                        return true;
                    }
                    //replace with navigate method when aspx pages are converted
                    $window.location.href = scope.href;
                };

                scope.track = function() {
                    if (system.utilities.isUndefinedOrNullOrEmpty(scope.originalItem) &&
                        system.utilities.isNotUndefinedOrNullOrEmpty(scope.item)) {
                        scope.originalItem = mapper.formatToTrackChanges(scope.item, scope.except);
                        newItem = scope.originalItem;
                    } else if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.originalItem)) {
                        newItem = mapper.formatToTrackChanges(scope.item, scope.except);
                    }
                    var formChanged = !angular.equals(newItem, scope.originalItem);
                    if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.target)) {
                        var id = '#' + scope.target;
                        element = angular.element(id);
                    } else {
                        element = angular.element(document.getElementsByClassName('track'));
                    }
                    if (formChanged && !element.hasClass("button-glowing-warning")) {
                        element.addClass("button-glowing-warning");
                        element = angular.element('.track-alert').on('click',
                            function(e) {
                                scope.href = e.target.href;
                                e.stopPropagation();
                                e.preventDefault();
                                scope.trackerControls.showModal();
                            });
                    } else if (!formChanged && element.hasClass("button-glowing-warning")) {
                        element.removeClass("button-glowing-warning");
                        angular.element('.track-alert').off('click');
                    }
                };

                scope.$watch('item',
                    function() {
                        scope.track();
                    },
                    true);

                scope.$on('reset-tracking',
                    function(e, item) {
                        if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.item) &&
                            system.utilities.isNotUndefinedOrNullOrEmpty(item)) {
                            if (scope.item.Id === item.Id) {
                                element.removeClass("button-glowing-warning");
                                angular.element('.track-alert').off('click');
                            }
                        }
                    });
            }
        };
    }]);