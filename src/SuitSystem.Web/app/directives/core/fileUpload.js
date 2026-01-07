angular.module('directives.iMPACT')
    .directive('fileUpload', ['$parse', function ($parse) {
        return {
            restrict: 'A',
            link: function(scope, elem, attrs) {
                var model = $parse(attrs.fileUpload);
                var modelSetter = model.assign;

                elem.bind('change',
                    function() {
                        scope.$apply(function() {
                            modelSetter(scope, elem[0].files[0]);
                        });
                    });
            }
        };
    }]);