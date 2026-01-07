angular.module('directives.common')
    .directive('sort', function () {
        return {
            restrict: 'A',
            link: function (scope, elem, attr) {
                elem.click(function() {
                    var sort = scope.sort;
                    if (system.utilities.isUndefinedOrNullOrEmpty(sort)) {
                        sort = {
                            descending: false
                        };
                    }
                    var column = attr.sort;
                    var thClass = sort.descending ? "tablesort-desc" : "tablesort-asc";
                    elem.parent().children().removeClass(thClass);
                    if (sort.column === column) {
                        sort.descending = !sort.descending;
                        thClass = sort.descending ? "tablesort-desc" : "tablesort-asc";
                        elem.addClass(thClass);
                    } else {
                        sort.column = column;
                        sort.descending = false;
                        elem.addClass("tablesort-asc");
                    }
                    scope.$apply();
                });
            }
        }
    });