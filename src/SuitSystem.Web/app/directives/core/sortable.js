angular.module('directives.common')
    .directive('sortable', function (ajax, flash, $timeout) {
        return {
            restrict: 'E',
            replace: true,
            scope: {
                index: '=sortOrder',
                items: '=',
                url: '=updateUrl',
                id: '=id',
                updateItems: '&'
            },
            templateUrl: function() {
                return 'directives/core/partials/sortable.tpl.html?' + window.impactVersion;
            },
            link: function(scope, ele) {
                scope.listItem = ele.parents('li').first();
                scope.sortOrder = scope.index + 1;
                scope.ul = $(scope.listItem).parent('ul');
                var numLength = scope.index.toString().length;
                scope.textBoxWidth = "width: " + (numLength * 5 + 24) + "px";

                scope.getValidStartIndex = function(index) {
                    return index < 0 ? 0 : index;
                };

                scope.getValidEndIndex = function(index) {
                    var total = scope.items.length;
                    return index > total ? total : index;
                };

                scope.updateList = function() {
                    var item = {
                        Id: scope.id,
                        SortOrder: scope.items
                    };
                    $timeout(function() {
                            ajax.post(scope.url, item).success(function(response) {
                                scope.updateItems();
                                flash.onEvent(response);
                            });
                        },
                        500);
                };

                scope.sortList = function(li, oldPosition, newPosition, resetAllIndices) {
                    var listLength = $(scope.ul).find('li').length;

                    if (oldPosition !== newPosition && newPosition >= 1 && newPosition <= listLength) {
                        $(li).effect('drop',
                            function() {
                                scope.ul = $(scope.listItem).parent('ul');
                                $(li).detach();
                                if (newPosition === listLength) {
                                    $(scope.ul).append(li);
                                } else {
                                    $(li).insertBefore($(scope.ul).find('li:eq(' + (newPosition - 1) + ')'));
                                }
                                if (resetAllIndices) {
                                    $(scope.ul).children('li').each(function(index) {
                                        $(this).find(".sort-list").val(index + 1);
                                    });
                                } else {
                                    $(scope.ul).find('li:eq(' + (oldPosition - 1) + ')').find('.sort-list')
                                        .val(oldPosition);
                                    $(scope.ul).find('li:eq(' + (newPosition - 1) + ')').find('.sort-list')
                                        .val(newPosition);
                                }
                                scope.updateList();
                                $(li).effect('slide');
                            });
                    }
                };

                scope.moveItem = function(oldPosition, newPosition, resetAllIndices) {
                    if (oldPosition === newPosition) {
                        $(scope.listItem).effect("highlight");
                    } else {
                        scope.sortList(scope.listItem, oldPosition, newPosition, resetAllIndices);
                    }
                };

                scope.getIndex = function() {
                    return system.utilities.parseIntValue($(scope.listItem).find('.sort-list').val());
                };

                scope.moveFirst = function() {
                    var index = scope.getIndex();
                    var temp = scope.items[index - 1];
                    scope.items.splice(index - 1, 1);
                    scope.items.unshift(temp);
                    scope.moveItem(index, 1, true);
                };

                scope.moveUp = function() {
                    var index = scope.getIndex();
                    var newIndex = scope.getValidStartIndex(index - 1);

                    system.utilities.swapArrayElements(scope.items, index - 1, newIndex - 1);
                    scope.moveItem(index, newIndex, false);
                };

                scope.moveDown = function() {
                    var index = scope.getIndex();
                    var newIndex = scope.getValidEndIndex(index + 1);

                    system.utilities.swapArrayElements(scope.items, index - 1, newIndex - 1);
                    scope.moveItem(index, newIndex, false);
                };

                scope.moveLast = function() {
                    var index = scope.getIndex();
                    var temp = scope.items[index - 1];
                    scope.items.splice(index - 1, 1);
                    scope.items.push(temp);

                    var listLength = $(scope.ul).find('li').length;
                    scope.moveItem(index, listLength, true);
                };

                scope.updateSortOrder = function() {
                    var index = $(scope.ul).children('li').index(scope.listItem);
                    var newIndex = scope.getIndex();
                    var listLength = $(scope.ul).find('li').length;
                    if (newIndex > listLength) {
                        newIndex = listLength;
                    }
                    var temp = scope.items[index];
                    scope.items.splice(index, 1);
                    scope.items.splice(newIndex - 1, 0, temp);
                    scope.moveItem(index + 1, newIndex, true);
                };

                scope.updateSortOrder2 = function(event) {
                    var $this = $(event.target);
                    if (event.which === 13) {
                        $timeout(function () {
                            $this.blur();
                        }, 0);
                    }
                };
            }
        };
    })
;