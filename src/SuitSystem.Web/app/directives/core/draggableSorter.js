angular.module('directives.common')
    .directive('draggableSorter', function (ajax, flash) {
        return {
            restrict: 'EA',
            scope: {
                url: '=updateUrl',
                id: '=id',
                updateItems: '&'
            },
            templateUrl: function () {
                return 'directives/core/partials/draggableSorter.tpl.html?' + window.impactVersion;
            },
            replace: true,
            link: function (scope, ele) {
                var listItem = ele.parent();
                var list = listItem.parent();

                var itemIds = [];
                list.sortable({
                    handle: '.drag-panel',
                    start: function (event, ui) {
                        listItem.removeClass('animate-hide');
                    },
                    stop: function (event, ui) {
                        scope.$apply(function () {
                            angular.forEach(list[0].children, function (value, index) {
                                angular.element(value).find('.sort-list').val(index+1);
                                itemIds.push(angular.element(value).data("id"));
                            });
                            var item = {
                                Id: scope.id,
                                SortOrder: itemIds
                            };
                            ajax.post(scope.url, item).success(function (response) {
                                scope.updateItems(response.Items);
                                listItem.addClass('animate-hide');
                                flash.onEvent(response.Alert);
                            });
                        });
                    }
                });
            }
        }
    });