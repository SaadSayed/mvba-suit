angular.module('directives.common')
    .directive('alert', function ($timeout, $rootScope) {
        return {
            restrict: 'E',
            replace: true,
            templateUrl: 'directives/core/partials/alert.tpl.html?' + window.impactVersion,
            link: function (scope) {
                $rootScope.$watch('alert', function () {
                    $timeout(function() {
                            if (system.utilities.isSuccess($rootScope.alert)) {
                                dismiss();
                            }
                        },
                        10000);
                });

                scope.dismiss = dismiss;

                function dismiss() {
                    $rootScope.alert.Text = null;
                    $rootScope.alert.Type = null;
                }
            }
        }
    });