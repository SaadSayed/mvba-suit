angular.module('directives.common')
    .directive('ngEnter', function () {
        return {
            restrict: 'A',
            link: function (scope, elem, attr) {
                elem.bind('keydown keypress', function (e) {
                    if (e.which === 13) {
                        scope.$apply(function () {
                            scope.$eval(attr.ngEnter);
                        });
                        e.preventDefault();
                    }
                });
            }
        }
    });