angular.module('directives.common')
    .directive('spinner', ['$http', function ($http) {
        return {
            restrict: 'EA',
            scope: {
                pageUrl: '=url'
            },
            // replace: true,
            templateUrl: 'directives/core/partials/spinner.tpl.html?' + window.impactVersion,
            link: function (scope) {
                scope.isPageLoading = function () {
                    if (scope.pageUrl === undefined) {
                        return $http.pendingRequests.length > 0;
                    }
                    else {
                        var match = underscore.find($http.pendingRequests, function (request) {
                            return request.url.indexOf(scope.pageUrl) > -1;
                        });
                        return match !== undefined;
                    }
                };

                var closeSpinnerModal = function () {
                    angular.element('#pageSpinnerModal').modal('hide');
                    angular.element('.modal-backdrop').remove();
                };

                scope.$watch(scope.isPageLoading, function (e) {
                    if (e) {
                        angular.element('#pageSpinnerModal').modal({
                            show: true,
                            backdrop: true
                        });
                    }
                    else {
                        closeSpinnerModal();
                    }
                });

                scope.$on('close-spinner', function () {
                    closeSpinnerModal();
                });
            }
        }
    }]);