angular.module('directives.common')
    .directive('focusOnBlur', function () {
        return {
            restrict: 'A',
            scope: {
                classType: '=focusOnBlur'
            },
            replace: true,
            link: function (scope, elem) {
                var input = angular.element(elem[0]);
                input.bind('blur', function () {
                    var focusOn = input.parents('form').find("." + scope.classType);
                    focusOn.focus();
                });
            }
        }
    });