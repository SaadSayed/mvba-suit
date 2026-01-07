angular.module('directives.iMPACT')
    .directive('breadcrumbs', ['sanitize', function (sanitize) {
        return {
            restrict: 'E',
            scope: {
                link1: '=?',
                title1: '=?',
                link2: '=?',
                title2: '=?',
                currentPageTitle: '=',
                orderNumber: '=?',
                historyTitle: '=',
                historyLink: '='
            },
            templateUrl: 'directives/core/partials/breadcrumbs.tpl.html?' + window.impactVersion,
            link: function (scope) {
                scope.canShow1 = system.utilities.isNotUndefinedOrNullOrEmpty(scope.link1);
                scope.canShow2 = system.utilities.isNotUndefinedOrNullOrEmpty(scope.link2);

                scope.href1 = '';
                scope.href2 = '';
                scope.sanitizedHistoryLink = '';
                scope.sanitizedHistoryTitle = '';

                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.link1)) {
                    scope.href1 = sanitize(scope.link1);
                }
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.link2)) {
                    scope.href2 = sanitize(scope.link2);
                }
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.historyLink)) {
                    scope.sanitizedHistoryLink = sanitize(scope.historyLink);
                }
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.historyTitle)) {
                    scope.sanitizedHistoryTitle = sanitize(scope.historyTitle);
                }

                scope.$watch('link1', function() {
                    scope.href1 = sanitize(scope.link1);
                });
                scope.$watch('link2', function() {
                    scope.href2 = sanitize(scope.link2);
                });
                scope.$watch('historyLink', function() {
                    scope.sanitizedHistoryLink = sanitize(scope.historyLink);
                });
                scope.$watch('historyTitle', function() {
                    scope.sanitizedHistoryTitle = sanitize(scope.historyTitle);
                });
            }
        }
    }]);