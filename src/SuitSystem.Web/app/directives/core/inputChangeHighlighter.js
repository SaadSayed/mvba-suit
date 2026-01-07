angular.module('directives.common')
    .directive('inputChangeHighlighter', function ($timeout) {
        return {
            restrict: 'A',
            link: function (scope, elem) {
                elem.blur(function () {
                    scope.elem = elem;
                    scope.valueChanged = true;
                });

                elem.click(function () {
                    scope.elem = elem;
                    scope.valueChanged = true;
                });
                scope.$on('update-status', function (e, status) {
                    if (scope.valueChanged) {
                        if (status === "error") {
                            angular.element(scope.elem).css("outline", "solid 2px #ff0000");
                            $timeout(function() {
                                angular.element(scope.elem).css("outline", "");
                            }, 5000);
                        }
                        if (status === "success") {
                            angular.element(scope.elem).css("outline", "solid 2px #458B00");
                            $timeout(function() {
                                angular.element(scope.elem).css("outline", "");
                            }, 2000);
                        }
                        scope.valueChanged = false;
                    }
                });
            }
        }
    });