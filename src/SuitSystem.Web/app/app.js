angular.module('iMPACT', [
        'ngRoute',
        'ngAnimate',
        'ngSanitize',
        'ui.mask',
        'multi-select',
        'iMPACT.routes',
        'directives.common',
        'directives.iMPACT',
        'iMPACT.Controllers',
        'services.Http',
        'services.Data',
        'services.Repository',
        'services.Directive'
    ])
    .config(['$routeProvider', '$httpProvider', function($routeProvider, $httpProvider) {
        $httpProvider.interceptors.push(function ($q, $location, flash) {
            return {
                responseError: function responseError(response) {
                    if (response.status === 403) {
                        $location.url('/error/401');
                        flash.onRedirectToErrorPage(response.data);
                    }
                    else if (response.status === 404) {
                        $location.url('/error/404');
                        flash.onRedirectToErrorPage(response.data);
                    } else {
                        var alert = response.data.Alert;
                        flash.onEvent(alert);
                    }
                    return $q.reject(response);
                }
            };
        });
        $routeProvider
            .otherwise({redirectTo: '/error/notFound'});
    }])
    .filter('removeSpaces', function() {
       return function(value) {
           return !value ? '' : value.replace(/ /g, '');
       };
    })
    .filter('lettersOnly', function() {
       return function(value) {
           return !value ? '' : value.toLowerCase().replace(/[^a-z]+/g, "");
       };
    })
    .run(['$rootScope', '$window', 'flash', function ($rootScope, $window, flash) {
        $rootScope.$on("$routeChangeSuccess", function () {
            flash.display();
            $window.scrollTo(0, 0);    //scroll to top of page after each route change
            if ($rootScope.scroll === true) {
                angular.element($window).unbind('scroll');
            }
        });
    }])
    .filter("fromNullableDate", function () {
        var re = /\/Date\(([0-9]*)\)\//;
        return function (x) {
            if (x === undefined || x === null) {
                return null;
            }
            var m = x.match(re);
            if (m) {
                return new Date(parseInt(m[1]));
            } else return null;
        };
    })
    .filter("asDate", function () {
        return function(input) {
            if (input === undefined) {
                return null;
            }
            return new Date(input);
        };
    })
    .filter("asRawHtml", function($sce) {
        return function(text) {
            return $sce.trustAsHtml(text);
        };
    })
    .filter('newlines', function() {
        return function(text) {
            if (text === undefined || text === null) {
                return text;
            }
            return text.replace(/\n/g, '<br/>');
        };
    })
    .filter('encode', function() {
        return window.encodeURIComponent;
    })
    .filter('nl2br', function(){
        //https://stackoverflow.com/questions/18235842/angularjs-remove-n-from-data
        return function(text){
            return text?text.replace(/\n/g, '<br/>'):'';
        };
    })
    .filter('fix2decimal', function(){
        //https://stackoverflow.com/questions/18235842/angularjs-remove-n-from-data
        return function(text){
            return text? text.toFixed(2) :'';
        };
    })
    .filter('customCurrency', ["$filter", "$locale", function ($filter, $locale) {
        //http://stackoverflow.com/questions/17441254/why-angularjs-currency-filter-formats-negative-numbers-with-parenthesis
        return function(amount, currencySymbol){
            var currency = $filter('currency'), formats = $locale.NUMBER_FORMATS;

            var new_amount;

            if(amount < 0){
                new_amount = currency(amount, currencySymbol).replace("(", "-").replace(")", "");
            }
            else {
                new_amount = currency(amount, currencySymbol);
            }
            if (new_amount === undefined || new_amount === null) {
                return new_amount;
            }
            return new_amount.replace(new RegExp('\\' + formats.DECIMAL_SEP + '\\d{2}'), '');
        };
    }])
    .constant('formatFactory', {
        // https://jsfiddle.net/scottux/sxh22hfz/
        currency: {
            pattern: /^[\(\-\+]?\d*,?\d*\.?\d+[\)]?$/,
            patternError: 'This field must be formatted as Currency.<br/>A sample valid input looks like: 1000.00',
            replace: /[,\$]/g,
            symbol: ''
        },
        percent: {
            pattern: /^\d+(\.\d+)?$/,
            patternError: 'The value you entered is not a valid percentage.',
            replace: /[,%]/g,
            symbol: '%'
        },
        phone: {
            pattern: /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/,
            patternError: 'This field must be formatted as a Phone Number.<br/>A sample valid input looks like 123-456-7890',
            replace: /[-\.\(\)\sa-zA-Z]/g
        }
    })
    .filter('percent', function () {
        return function (input) {
            if (!input || isNaN(input)) {
                return;
            } else {
                return input + '%';
            }
        };
    })
    .filter('phone', function () {
        'use strict';

        return function (input, parens, separator) {
            var out,
                arrOut,
                i;

            if (!input) {
                return;
            } else {
                if (!isNaN(input)) {
                    input = input.toString();
                }
                separator = separator || '-';
                input = input.replace(' ', '');
                input = input.replace('(', '');
                input = input.replace(')', '');
                input = input.replace('.', '');

                arrOut = input.split('');

                // Loop through the array and remove anything that's NaN
                for (i = 0; i < arrOut.length; i++) {
                    if (isNaN(parseInt(arrOut[i], 10))) {
                        arrOut.splice(i, 1);
                    }
                }

                // Put all the separators back
                arrOut.splice(0, 0, '(');
                arrOut.splice(4, 0, ') ');
                arrOut.splice(8, 0, separator);
                out = arrOut.join('');

                return out;
            }
        };
    })
    .directive('quickInput', function () {
        return {
            scope: true,
            replace: true,
            transclude: true,
            template: '<span class="form-group"><span ng-transclude></span><ul ng-if="modelCtrl.$invalid && modelCtrl.$touched"><li class="error" ng-if="modelCtrl.$error.required || modelCtrl.$error.parse">This field is required.</li><li class="error" ng-show="modelCtrl.$error.pattern && format.patternError">{{format.patternError}}</li></ul></span>',
            controller: function ($scope) {
                this.setFormatting = function (format) {
                    $scope.format = format;
                };

                this.setLabel = function (label) {
                    $scope.label = label;
                };

                this.setId = function (id) {
                    $scope.id = id;
                };

                this.setModelCtrl = function (modelCtrl) {
                    $scope.modelCtrl = modelCtrl;
                };
            }
        };
    })
    .directive('field', function () {
        return {
            require: ['ngModel', '?^quickInput', '?^form'],
            link: function (scope, element, attrs, ctrls) {
                var ngModelCtrl = ctrls[0],
                    quickInputCtrl = ctrls[1],
                    ngFormCtrl = ctrls[2];
                // Give the input its name
                ngModelCtrl.$name = attrs.id;
                // Tell the form all about it
                if (ngFormCtrl) {
                    ngFormCtrl.$addControl(ngModelCtrl);
                }
                if (quickInputCtrl) {
                    quickInputCtrl.setLabel(attrs.title);
                    quickInputCtrl.setId(attrs.id);
                    quickInputCtrl.setModelCtrl(ngModelCtrl);
                }
            }
        };
    })
    .directive('format', function ($filter, formatFactory) {
        return {
            scope: true,
            restrict: 'A',
            require: ['ngModel', '?^quickInput'],
            link: function(scope, element, attrs, ctrls) {
                var ngModelCtrl = ctrls[0],
                    quickInputCtrl = ctrls[1],
                    thisFormat = formatFactory[attrs.format];

                // This is the toModel routine
                var parser = function(value) {
                        if (!value) {
                            return undefined;
                        }
                        // get rid of currency indicators
                        value = value.toString().replace(thisFormat.replace, '');
                        // Check for parens, currency filter (5) is -5
                        var removeParens = value.replace(/[\(\)]/g, '');
                        // having parens indicates the number is negative
                        if (value.length !== removeParens.length) {
                            value = -removeParens;
                        }
                        return value || undefined;
                    },
                    // This is the toView routine
                    formatter = function(value) {
                        // the currency filter returns undefined if parse error
                        return $filter(attrs.format)(parser(value), "") || thisFormat.symbol || '';
                    };

                // This sets the format/parse to happen on blur/focus
                element.on("blur",
                    function() {
                        ngModelCtrl.$setViewValue(formatter(this.value));
                        ngModelCtrl.$render();
                    }).on("focus",
                    function() {
                        ngModelCtrl.$setViewValue(parser(this.value));
                        ngModelCtrl.$render();
                    });

                // Model Formatter
                ngModelCtrl.$formatters.push(formatter);
                // Model Parser
                ngModelCtrl.$parsers.push(parser);

                if (quickInputCtrl) {
                    quickInputCtrl.setFormatting(thisFormat);
                }
            }
        };
    })
    .filter('highlight', function () {
        //http://stackoverflow.com/questions/23285196/highlight-search-result-using-angular-js-and-ui-utils
        return function(text, search, caseSensitive) {
            if (text && (search || angular.isNumber(search))) {
                text = text.toString();
                search = search.toString();
                if (caseSensitive) {
                    return text.split(search).join('<span class="ui-match">' + search + '</span>');
                } else {
                    return text.replace(new RegExp(search, 'gi'), '<span class="ui-match">$&</span>');
                }
            } else {
                return text;
            }
        };
    });