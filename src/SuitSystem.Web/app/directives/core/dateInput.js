angular.module('directives.iMPACT')
    .directive('dateInput', function ($filter) {
        return {
            restrict: 'E',
            scope: {
                item: '=ngModel',
                id: '=inputId',
                label: '=?label',
                display: '=?',
                defaultTodayDate: '=?',
                tabindex: '=?',
                whenChanged: '&',
                onBlur: '&'
            },
            require: 'ngModel',
            replace: true,
            templateUrl: 'directives/core/partials/dateInput.tpl.html?' + window.impactVersion,
            link: function(scope, element) {
                if (scope.defaultTodayDate === undefined) {
                    scope.defaultTodayDate = false;
                }
                if (scope.display === undefined) {
                    scope.display = false;
                }

                scope.tryGetDate = function() {

                    if (scope.defaultTodayDate) {
                        return system.utilities.getCurrentDate();
                    } else if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.item)) {
                        var re = /\/Date\((-?[0-9]*)\)\//; // JSON date 
                        if (scope.item.match(re)) {
                            return new Date(parseInt(regexMatch[1]));
                        } 
                        re = /^\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d/; // ISO date
                        if (scope.item.match(re)) {
                            return new Date(scope.item);
                        }
                        re = /(\d{1,2})\/(\d{1,2})\/(\d{4})/; // user typed date: m(m)/d(d)/yyyy
                        if (scope.item.match(re)) {
                            return new Date(scope.item);
                        }
                    }
                    return null;
                };

                scope.updateDate = function () {
                    if (scope.defaultTodayDate) {
                        scope.item = system.utilities.getCurrentDate();
                        var dateElement3 = angular.element(element[0]).find('span.date');
                        dateElement3.datepicker('update', scope.item);
                        return;
                    }
                    if (system.utilities.isUndefinedOrNullOrEmpty(scope.item)) {
                        return;
                    }
                    var date = scope.tryGetDate();
                    if (date === null) {
                        return;
                    }
                    var dateElement4 = angular.element(element[0]).find('span.date');
                    dateElement4.datepicker('update', $filter('date')(date, "MM/dd/yyyy"));
                };

                scope.changed = function() {
                    if (scope.whenChanged === undefined) {
                        return;
                    }
                    scope.whenChanged();
                };

                scope.validateDate = function() {
                    var value = dateElement[0].children[0].value;
                    if (system.utilities.validateDate(dateElement, value)) {
                        if (angular.element(element[0]).parent().hasClass('has-error')) {
                            angular.element(element[0]).parent().removeClass('has-error');
                            angular.element(element[0]).parent().find(".error-block").text("");
                        }
                        if (scope.onBlur !== undefined) {
                            scope.onBlur();
                        }
                    }
                };

                scope.changeDate = function() {
                    if (scope.item === null) {
                        scope.item = angular.element(element[0]).find('.date-field').val();
                    }
                    if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.item)) {
                        scope.updateDate();
                        scope.validateDate();
                    }
                };

                scope.$watch('item',
                    function() {
                        if (scope.defaultTodayDate) {
                            scope.item = system.utilities.getCurrentDate();
                            var dateElement3 = angular.element(element[0]).find('span.date');
                            dateElement3.datepicker('update', scope.item);
                            return;
                        }
                        if (system.utilities.isUndefinedOrNullOrEmpty(scope.item)) {
                            return;
                        }
                        var date = scope.tryGetDate();
                        if (date === null) {
                            return;
                        }
                        var dateElement4 = angular.element(element[0]).find('span.date');
                        dateElement4.datepicker('update', $filter('date')(date, "MM/dd/yyyy"));
                    });

                if (scope.display !== true) {
                    var dateElement = angular.element(element[0]).find('span.date');
                    dateElement.datepicker({
                            autoclose: true,
                            forceParse: true,
                            showOnFocus: false,
                            orientation: "auto",
                            zIndexOffset: 2000,
                            todayHighlight: true
                        })
                        .change(scope.changeDate())
                        .on('changeDate',
                            function(e) {
                                scope.item = angular.element(element[0]).find('.date-field').val();
                                scope.changeDate();
                            });

                    $('.date').removeClass('has-error');
                    if (scope.defaultTodayDate) {
                        var date = system.utilities.getCurrentDate();
                        var dateElement2 = angular.element(element[0]).find('span.date');
                        dateElement2.datepicker('update', date);
                    }
                }
            }
        };
    });