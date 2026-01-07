angular.module('directives.iMPACT')
    .directive('dateRange', function ($filter) {
        return {
            restrict: 'E',
            scope: {
                item1: '=ngModelFrom',
                item2: '=ngModelTo',
                id1: '=inputIdFrom',
                id2: '=inputIdTo',
                label: '=label',
                display: '=?',
                defaultTodayDate: '=?',
                required: '=?'
            },
            replace: true,
            templateUrl: 'directives/core/partials/dateRange.tpl.html?' + window.impactVersion,
            link: function (scope, element) {
                if (scope.defaultTodayDate === undefined) {
                    scope.defaultTodayDate = false;
                }
                if (scope.required === undefined) {
                    scope.required = false;
                }

                if (scope.display !== true) {
                    scope.$watch('item1', function () {
                        if (scope.item1 != undefined) {
                            var re = /\/Date\((-?[0-9]*)\)\//;
                            var regexMatch = scope.item1.match(re);
                            if (regexMatch) {
                                scope.item1 = $filter('date')(new Date(parseInt(regexMatch[1])), "MM/dd/yyyy");
                                var dateElement3 = angular.element(element[0]).find('span.date1');
                                dateElement3.datepicker('update', scope.item1);
                            }
                        }
                    });

                    scope.$watch('item2', function () {
                        if (scope.item2 != undefined) {
                            var re = /\/Date\((-?[0-9]*)\)\//;
                            var regexMatch = scope.item2.match(re);
                            if (regexMatch) {
                                scope.item2 = $filter('date')(new Date(parseInt(regexMatch[1])), "MM/dd/yyyy");
                                var dateElement3 = angular.element(element[0]).find('span.date2');
                                dateElement3.datepicker('update', scope.item2);
                            }
                        }
                    });

                    var date1 = angular.element(element[0]).find('span.date1');
                    date1.datepicker({
                        autoclose: true,
                        forceParse: true,
                        showOnFocus: false,
                        todayHighlight: true
                    }).on('changeDate', function(e){
                        var item = angular.element(element[0]).find('.dateValue1').val();
                        scope.item1= $filter('date')(new Date(item), "MM/dd/yyyy");
                    });

                    if (scope.defaultTodayDate) {
                        var currentDate = system.utilities.getCurrentDate();
                        date1.datepicker('update', currentDate);
                    }

                    var date2 = angular.element(element[0]).find('span.date2');
                    date2.datepicker({
                        autoclose: true,
                        forceParse: true,
                        showOnFocus: false,
                        todayHighlight: true
                    }).on('changeDate', function(e){
                        var item = angular.element(element[0]).find('.dateValue2').val();
                        scope.item2 = $filter('date')(new Date(item), "MM/dd/yyyy");
                    });

                    if (scope.defaultTodayDate) {
                        var currentDate = system.utilities.getCurrentDate();
                        date2.datepicker('update', currentDate);
                    }

                    scope.validateRange = function (startDate, endDate) {
                        if (system.utilities.isUndefinedOrNullOrEmpty(startDate) || system.utilities.isUndefinedOrNullOrEmpty(endDate)) {
                            return;
                        }
                    };

                    scope.validateDate1 = function() {
                        if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.item1)) {
                            var startDate = new Date(scope.item1);
                            var formattedDate = system.utilities.formatDate(startDate);
                            if (system.utilities.validateDate(date1, formattedDate)) {
                                scope.item1 = formattedDate;
                                date1.datepicker('update', formattedDate);
                            }
                        }
                    };

                    scope.validateDate2 = function() {
                        if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.item2)) {
                            var endDate = new Date(scope.item2);
                            var formattedDate = system.utilities.formatDate(endDate);
                            if (system.utilities.validateDate(date2, formattedDate)) {
                                scope.item2 = formattedDate;
                                date2.datepicker('update', formattedDate);
                            }
                        }
                    };
                }
            }
        }
    });