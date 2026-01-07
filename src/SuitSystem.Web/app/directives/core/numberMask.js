angular.module('directives.common')
    .directive('numberMask', function () {
        return {
            restrict: 'A',
            require: '?ngModel',
            link: function (scope, element, attrs, ctrl) {
                if (!ctrl) {
                    return;
                }

                scope.format = function (value) {
                    // http://stackoverflow.com/questions/2901102/how-to-print-a-number-with-commas-as-thousands-separators-in-javascript/10899795#10899795
                    if (system.utilities.isUndefinedOrNullOrEmpty(value)) {
                        return value;
                    }
                    var parts = value.toString().split(".");
                    var formattedValue = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",") + (parts.length > 1 ? "." + parts[1] : "");
                    return formattedValue;
                };

                scope.parse = function(value) {
                    if (system.utilities.isUndefinedOrNullOrEmpty(value)) {
                        return value;
                    }
                    var x = value.toString().replace(/,/g,'');
                    if (x.length === 1 && x === '-') {
                        return x;
                    }
                    if (x.length === 1 && x === '.') {
                        return '0'+ x;
                    }
                    if (x.length > 1 && x[x.length-1] === '.') {
                        return parseFloat(x.substring(0, x.length - 2)) + '.';
                    }
                    var number = parseFloat(x);
                    return isNaN(number) ? '' : number;
                };

                var state;

                scope.$watch(attrs['ngModel'], function (newState) {
                    if (newState !== state) {
                        state = newState;
                        var value = scope.parse(state);
                        var formattedValue = scope.format(value);

                        ctrl.$modelValue = value;
                        if (ctrl.$viewValue !== formattedValue) {
                            if (system.utilities.isUndefinedOrNullOrEmpty(formattedValue)) {
                                formattedValue = null;
                            }
                            ctrl.$setViewValue(formattedValue);
                            ctrl.$render();
                        }
                    }
                });
            }
        }
    });