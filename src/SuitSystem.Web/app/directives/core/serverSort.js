angular.module('directives.common')
    .directive('serverSort', function () {
        return {
            restrict: 'A',
            link: function(scope, elem, attr) {
                elem.click(function() {
                    scope.list = [];
                    var sortBy = attr.serverSort;
                    var data = {
                        SortBy: sortBy
                    };
                    if (scope.sort.column === sortBy) {
                        data.OrderByDescending = !scope.sort.descending;
                    } else {
                        data.OrderByDescending = false;
                    }
                    scope.sortList(data,
                        function() {
                            scope.sort = {
                                column: data.SortBy,
                                descending: data.OrderByDescending
                            };
                            var thClass = scope.sort.descending ? "tablesort-desc" : "tablesort-asc";
                            elem.parent().children().removeClass("tablesort-desc");
                            elem.parent().children().removeClass("tablesort-asc");
                            elem.addClass(thClass);
                        });
                });
            }
        };
    });