angular.module('directives.iMPACT')
    .directive('triStateButton', function () {
        return {
            restrict: 'E',
            scope: {
                btnId: '=',
                btnName: '=',
                label: '=',
                item: '=ngModel',
                callBack: '&callBack'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/triStateButton.tpl.html?' + window.impactVersion;
            },
            link: function (scope) {

                scope.update = function (item) {
                    if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.callBack)) {
                        scope.callBack(item);
                    }
                }
            }
        }
    });