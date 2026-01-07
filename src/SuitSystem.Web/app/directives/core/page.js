angular.module('directives.common')
    .controller('pageCtrl', function ($scope, ajax, $rootScope) {

        $scope.setPageSize = function () {
            var pageSize = localStorage.getItem('pageSize');
            if (system.utilities.isUndefinedOrNullOrEmpty(pageSize)) {
                pageSize = 100;
            }
            $scope.pageSize = pageSize;
        };

        $scope.setTotalPages = function (total) {
            if ($scope.totalCount === -1) {
                $scope.totalCount = total;
                if (system.utilities.isUndefinedOrNullOrEmpty($scope.pageSize) || system.utilities.isUndefinedOrNullOrEmpty(total)) {
                    $scope.totalPages = 1;
                } else {
                    $scope.totalPages = Math.ceil(total / $scope.pageSize);
                }
            }
        };

        $scope.resetPaging = function (currentPage) {
            $scope.currentPage = currentPage;
            var startRange = Math.max(0, currentPage - 4);
            var endRange = Math.max(9, currentPage + 5);
            $scope.pages = underscore.range(startRange, Math.min($scope.totalPages, endRange));
        };

        $scope.firstPage = function () {
            var currentPage = $scope.currentPage;
            if (currentPage > 0) {
                $scope.getPage(0); // this fetches the data
            }
        };

        $scope.lastPage = function () {
            var currentPage = $scope.currentPage;
            if (currentPage < $scope.totalPages - 1) {
                $scope.getPage($scope.totalPages - 1); // this fetches the data
            }
        };

        $scope.previousPage = function () {
            var newPage = 0;
            if ($scope.currentPage >= 1) {
                newPage = $scope.currentPage - 1;
                if (newPage >= 0 && newPage <= $scope.totalPages - 1) {
                    $scope.getPage(newPage); // this fetches the data
                }
            }
        };

        $scope.nextPage = function () {
            var newPage;
            if ($scope.currentPage < $scope.totalPages) {
                newPage = $scope.currentPage + 1;
            }
            else {
                newPage = $scope.totalPages - 1;
            }
            if (newPage > 0 && newPage < $scope.totalPages) {
                $scope.getPage($scope.currentPage + 1); // this fetches the data
            }
        };

        $rootScope.fetching = false;
        $scope.getPage = function (pageNum) {
            var currentPage = pageNum;
            var url = $scope.pageUrl;
            var url_length = url.length;
            if (url_length === 0) {
                return;
            }
            if (url[0] !== '/') {
                url = '/' + url;
            }
            if (url[url_length - 1] !== '/') {
                url = url + '/';
            }
            $scope.list = [];
            if ($scope.post) {
                if ($rootScope.fetching) {
                    return;
                }
                $rootScope.fetching = true;
                if ($scope.data === undefined) {
                    $scope.data = {};
                }

                $scope.data.PageSize = $scope.pageSize;
                $scope.data.PageNumber = pageNum;
                $scope.data.NewSearch = $scope.NewSearch;

                ajax.post(url, $scope.data).success(function (response) {
                    $rootScope.fetching = false;
                    $scope.list = response.List;
                    if ($scope.action !== undefined) {
                        $scope.action(response);
                    }
                    $scope.setTotalPages(response.TotalCount);
                    var items;
                    if (!system.utilities.isUndefinedOrNullOrEmpty(response.Items)) {
                        items = response.Items;
                    }
                    else {
                        items = response.List;
                    }
                    var currentPageSize = items.length;
                    var from = currentPageSize === 0 ? 0 : $scope.pageSize * currentPage + 1;
                    var to = currentPageSize === 0 ? 0 : $scope.pageSize * currentPage + currentPageSize;
                    $scope.currentPageSizeDisplay = from + " to " + to;
                    if (currentPageSize < $scope.pageSize) {
                        $scope.totalPages = currentPage + 1;
                    }
                    $scope.resetPaging(currentPage);
                });
            }
            else {
                if ($rootScope.fetching) {
                    return;
                }
                $rootScope.fetching = true;
                url = url + $scope.pageSize + '/' + pageNum;

                if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.searchTerm)) {
                    url = url + '/' + encodeURIComponent($scope.searchTerm);
                }

                if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.NewSearch)) {
                    var newSearch = $scope.NewSearch ? 'true' : 'false';
                    url = url + '/' + encodeURIComponent(newSearch);
                }

                ajax.get(url).success(function (response) {
                    $rootScope.fetching = false;
                    $scope.list = response.List;
                    if ($scope.action !== undefined) {
                        $scope.action(response);
                    }
                    $scope.setTotalPages(response.TotalCount);
                    if (response.List.length < $scope.pageSize) {
                        $scope.totalPages = currentPage + 1;
                    }
                    $scope.resetPaging(currentPage);
                });
            }
            if ($scope.NewSearch) {
                $scope.NewSearch = false;
            }
        };

        var setUpPaging = function () {
            if ($scope.show) {
                $scope.totalCount = -1;
                $scope.setPageSize();
                $scope.getPage(0); // this fetches the data
            }
        };

        if ($scope.load) {
            setUpPaging();
        }

        $scope.$watch('list', function() {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.list)) {
                $scope.totalCount = -1;
            }
            else if ($scope.list.length === 0) {
                $scope.totalCount = -1;
            }
        });

        $scope.$on("search", function (e, data, action) {
            if ($scope.post) {
                $scope.data = data;
                $scope.action = action;
            }
            $scope.NewSearch = true;
            setUpPaging();
        });

        $scope.$on('pagerTypeChanged', function (e, pagerType) {
            $scope.show = pagerType === 'page';
            setUpPaging();
        });

        $scope.$on('pageSizeChanged', function () {
            $scope.setPageSize();
        });
    })
    .directive('page', function () {
        return {
            restrict: 'EA',
            scope: {
                list: '=',
                pageUrl: '=',
                countUrl: '=',
                clearAfter: '=',
                //pageSize: '=?',
                searchTerm: '=',
                post: '=',
                data: '=?',
                show: '=',
                load: '='
            },
            replace: true,
            controller: 'pageCtrl',
            templateUrl: 'directives/core/partials/page.tpl.html?' + window.impactVersion
        };
    });