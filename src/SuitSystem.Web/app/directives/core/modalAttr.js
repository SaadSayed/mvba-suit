angular.module('directives.common')
    .directive('modalAttr', function () {
        return {
            restrict: 'A',
            scope: {
            },
            link: function (scope, elem, attr) {
                scope.id = attr.id;

                scope.$on('close-modal', function() {
                    var id = "#"+ scope.id;
                    angular.element(id).modal('hide');
                });
            }
        }
    });