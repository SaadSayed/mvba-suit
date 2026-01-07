angular.module('directives.common')
    .directive('scroll', function (ajax, $window, $timeout, $rootScope) {
        return {
            restrict: 'EA',
            scope: {
                list: '=',
                pageUrl: '=',
                clearAfter: '=',
                searchTerm: '=',
                post: '=',
                data: '=?',
                show: '=',
                load: '='
            },
            link: function (scope, elem) {
                var element, pageNum, paging;

                scope.setPageSize = function () {
                    var pageSize = localStorage.getItem('pageSize');
                    if (system.utilities.isUndefinedOrNullOrEmpty(pageSize)) {
                        pageSize = 100;
                    }
                    scope.pageSize = pageSize;
                };

                scope.nextPage = function (pageNumber) {
                    if (!paging) {
                        return;
                    }
                    var url = scope.pageUrl;
                    var urlLength = url.length;
                    if (urlLength === 0) {
                        return;
                    }
                    if (url[0] !== '/') {
                        url = '/' + url;
                    }
                    if (url[urlLength - 1] !== '/') {
                        url = url + '/';
                    }

                    if (scope.post) {
                        if (scope.data === undefined) {
                            scope.data = {};
                        }

                        scope.data.PageSize = scope.pageSize;
                        scope.data.PageNumber = pageNumber;
                        scope.data.NewSearch = scope.NewSearch;

                        ajax.post(url, scope.data).success(function (response) {
                            if (response.List.length === 0) {
                                paging = false;
                                if (scope.action !== undefined) {
                                    scope.action(response);
                                }
                            }
                            else {
                                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.clearAfter) && (pageNumber % scope.clearAfter === 0)) {
                                    scope.list = scope.list.slice(response.PageSize);
                                }
                                scope.list = scope.list.concat(response.List);
                                if (response.Filters !== undefined) {
                                    scope.Filters = response.Filters;
                                }
                                if (scope.action !== undefined) {
                                    scope.action(response);
                                }
                            }
                        });
                    }
                    else {
                        url = url + scope.pageSize + '/' + pageNumber;

                        if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.searchTerm)) {
                            url = url + '/' + encodeURIComponent(scope.searchTerm);
                        }

                        if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.NewSearch)) {
                            var newSearch = scope.NewSearch ? 'true' : 'false';
                            url = url + '/' + encodeURIComponent(newSearch);
                        }

                        ajax.get(url).success(function (response) {
                            if (response.List.length === 0) {
                                paging = false;
                            }
                            else {
                                if (!system.utilities.isUndefinedOrNullOrEmpty(scope.clearAfter) && (pageNumber % scope.clearAfter === 0)) {
                                    scope.list = scope.list.slice(response.PageSize);
                                }
                                scope.list = scope.list.concat(response.List);
                                if (response.Filters !== undefined) {
                                    scope.Filters = response.Filters;
                                }
                                if (scope.action !== undefined) {
                                    scope.action(response);
                                }
                            }
                        });
                    }
                    if (scope.NewSearch) {
                        scope.NewSearch = false;
                    }
                };

                var setUpScrolling = function () {
                    if (scope.show) {
                        element = elem[0];
                        pageNum = 0;
                        paging = true;
                        scope.setPageSize();

                        angular.element($window).scroll(function () {
                            var borders = element.getBoundingClientRect();
                            //if (element.scrollTop + element.offsetHeight + 30 >= element.scrollHeight) {
                            $timeout(function() {
                                if ($window.innerHeight > borders.bottom + 10) {
                                    if (ajax.hasNoPendingHttpRequests()) {

                                        pageNum = pageNum + 1;
                                        scope.nextPage(pageNum);
                                    }
                                }
                            }, 10);
                        });
                        scope.list = [];
                        scope.nextPage(pageNum);
                    }
                    else {
                        angular.element($window).unbind('scroll');
                    }
                };

                if (scope.load) {
                    $rootScope.scroll = true;
                    setUpScrolling();
                }

                scope.$on("search", function (e, data, action) {
                    if (scope.post) {
                        scope.data = data;
                        scope.action = action;
                    }
                    scope.NewSearch = true;
                    setUpScrolling();
                });

                scope.$on('pageSizeChanged', function () {
                    scope.setPageSize();
                });

                scope.$on('pagerTypeChanged', function (e, pagerType) {
                    scope.show = pagerType === 'scroll';
                    setUpScrolling();
                });
            }
        }
    });