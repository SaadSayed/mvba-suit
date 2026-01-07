//source: http://stackoverflow.com/questions/12648466/how-can-i-get-angular-js-checkboxes-with-select-unselect-all-functionality-and-i
angular.module('directives.common')
    .directive('selectAll', function () {
        return {
            restrict: 'A',
            replace: true,
            link: function (scope, elem, attr) {
                scope.selectAction = {};
                if (attr.selectAction !== undefined) {
                    scope.selectAction[attr.selectAction] = false;
                }

                //var parts = attr.selectAll.split('.');
                var s = attr.selectAll;
                var level = attr.level;

                var index = s.lastIndexOf('.');
                var parts = [];
                parts.push(s.substring(0, index));
                parts.push(s.substring(index + 1));

                var listParts = [];
                if (level === "2") {
                    var index2 = parts[0].lastIndexOf('.');
                    listParts.push(parts[0].substring(0, index2));
                    listParts.push(parts[0].substring(index2 + 1));
                }

                elem.attr('type', 'checkbox');
// ReSharper disable once UnusedParameter
                elem.bind('change', function (evt) {
                    scope.$apply(function () {
                        var setValue = elem.prop('checked');
                        if (level === "2") {
                            angular.forEach(scope.$eval(listParts[0]), function (u) {
                                angular.forEach(u[listParts[1]], function (v) {
                                    v[parts[1]] = setValue;
                                });
                            });
                        }
                        else {
                            angular.forEach(scope.$eval(parts[0]), function (v) {
                                v[parts[1]] = setValue;
                            });
                        }
                        if (attr.selectAction !== undefined) {
                            scope.selectAction[attr.selectAction] = setValue ? true : false;
                        }
                    });
                });
                if (level === "2") {
                    scope.$watch(listParts[0], function (newVal) {
                        var hasTrue, hasFalse;
                        var anyTrue = false;
                        angular.forEach(newVal, function (u) {
                            angular.forEach(u[listParts[1]], function (v) {
                                if (v[parts[1]]) {
                                    anyTrue = true;
                                    return;
                                }
                            });
                        });
                        if (attr.selectAction !== undefined) {
                            scope.selectAction[attr.selectAction] = anyTrue ? true : false;
                        }
                        angular.forEach(newVal, function (u) {
                            angular.forEach(u[listParts[1]], function (v) {
                                if (v[parts[1]]) {
                                    hasTrue = true;
                                } else {
                                    hasFalse = true;
                                }
                            });
                        });
                        if (hasTrue && hasFalse) {
                            elem.attr('checked', false);
                        } else {
                            elem.attr('checked', hasTrue);
                        }
                    }, true);
                }
                else {
                    scope.$watch(parts[0], function (newVal) {
                        var hasTrue, hasFalse;
                        var anyTrue = false;
                        angular.forEach(newVal, function (v) {
                            if (v[parts[1]]) {
                                anyTrue = true;
                                return;
                            }
                        });
                        if (attr.selectAction !== undefined) {
                            scope.selectAction[attr.selectAction] = anyTrue ? true : false;
                        }
                        angular.forEach(newVal, function (v) {
                            if (v[parts[1]]) {
                                hasTrue = true;
                            } else {
                                hasFalse = true;
                            }
                        });
                        if (hasTrue && hasFalse) {
                            elem.attr('checked', false);
                        } else {
                            elem.attr('checked', hasTrue);
                        }
                    }, true);
                }

                scope.$on('un-check-select-all', function () {
                    elem.attr('checked', false);
                });

                scope.uncheckSelectAll = function () {
                    elem.attr('checked', false);
                };
            }
        }
    });