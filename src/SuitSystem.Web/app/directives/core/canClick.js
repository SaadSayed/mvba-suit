angular.module('directives.iMPACT')
    .directive('canClick', function () {
        return {
            restrict: 'A',
            scope: {
                hasPermission: '=canClick'
            },
            link: function (scope, elem) {
                scope.$watch(scope.hasPermission, function () {
                    if (!scope.hasPermission) {
                        angular.element(elem[0]).removeAttr('href');
                    }
                });

            }
        }
    });