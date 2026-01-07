angular.module('directives.common')
    .directive('goto', function ($location) {
        return {
            restrict: 'A',
            scope: {
                url: '=goto'
            },
            link: function (scope, elem) {
                elem.addClass("cursor");
                elem.click(function () {
                    scope.$apply(function () {
                        $location.path(scope.url);
                    });
                });
            }
        }
    });