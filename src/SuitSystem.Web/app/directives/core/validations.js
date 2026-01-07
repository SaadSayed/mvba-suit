//source: http://stackoverflow.com/questions/16091218/angularjs-allows-only-numbers-to-be-typed-into-a-text-box

angular.module('directives.common')
    .directive('number', function () {
        return {
            restrict: 'A',
            require: '?ngModel',
            link: function (scope, element, attrs, model) {
                if (!model) return;
                model.$parsers.unshift(function (inputValue) {
                    var digits = inputValue.split('').filter(function (s) {
                        return (!isNaN(s) && s !== ' ');
                    }).join('');
                    model.$viewValue = digits;
                    model.$render();
                    return digits;
                });
            }
        };
    })
    .directive('validate', function () {
        return {
            restrict: 'E',
            scope: false,
            link: function (scope) {
                scope.validation = {
                    HasErrors: false
                };

                var validate_form = function (delegate) {
                    system.validations.update = 0;
                    angular.forEach(system.validations.form, function (validation) {
                        validation.onSubmit = false;
                    });

                    scope.$broadcast('show-errors-on-submit');

                    scope.$watch(system.validations.update, function () {
                        if (system.validations.update === scope.item.Validation.Properties.length) {
                            var isValid = !system.validations.hasErrors();
                            // scope.$broadcast('validation-error-reset', isValid);
                            if (delegate !== undefined && isValid) {
                                delegate(isValid);
                            }
                        }
                    });
                };

                scope.validate = function (className, delegate) {
                    system.validations.update = 0;
                    system.validations.ClassName = className;
                    angular.forEach(system.validations.form, function (validation) {
                        validation.onSubmit = false;
                    });

                    scope.$broadcast('show-errors-on-submit');

                    scope.$watch(system.validations.update, function () {
                        var isValid = !system.validations.hasErrors();
                        if (delegate !== undefined && isValid) {
                            delegate();
                        }
                    });
                };

                scope.$on('validate-on-submit', function (e, delegate) {
                    validate_form(delegate);
                });
            }
        }
    })
    .directive('showErrors', function () {
        return {
            restrict: 'A',
            require: '^form',
            scope: {
                validation: '=showErrors'
            },
            link: function (scope, element) {
                var input = angular.element(element[0].querySelector("[ng-model]"));
                var model = input.attr("ng-model");
                if (model === null || model === undefined) {
                    console.log("input " + JSON.stringify(input) + " has null or undefined ng-model");
                    return;
                }
                var className = '';
                var split = model.split('.');
                var propertyName = split[split.length - 1];
                // drop down list
                if (propertyName === 'SelectedValue' && split.length > 1) {
                    propertyName = split[split.length - 2];
                }
                // multi select list
                if (propertyName === 'SelectedValues' && split.length > 1) {
                    propertyName = split[split.length - 2];
                }
                // radio button
                if ((propertyName === 'SelectedKey' || propertyName === 'SelectedId') && split.length > 1) {
                    propertyName = split[split.length - 2];
                }

                if (split.length > 1 && propertyName !== 'SelectedValue' && propertyName !== 'SelectedValues') {
                    className = split[split.length - 2];
                }

                var errorBlock = angular.element(element[0].querySelector(".error-block"));

                input.bind('change', function () {
                    element.removeClass('has-error');
                    errorBlock.text("");
                });

                input.bind('blur', function () {
                    var error = hasErrors();
                    system.validations.add(className, propertyName, error, false);
                    if (scope.validation !== undefined && scope.validation !== null) {
                        scope.validation.HasErrors = error;
                    }
                    if (error) {
                        scope.$emit('errors-on-submit');
                    }
                });

                system.validations.add(className, propertyName, false, false);

                scope.$on('show-errors-on-submit', function () {
                    var hasError = hasErrors();
                    system.validations.add(className, propertyName, hasError, true);
                    system.validations.hasAnyError = hasError;
                    system.validations.update = system.validations.update + 1;
                });

                function hasErrors() {
                    var hasAnyErrors = false;
                    if (system.utilities.isUndefinedOrNull(scope.validation) || system.utilities.isUndefinedOrNull(scope.validation.Properties)) {
                        return false;
                    }
                    angular.forEach(scope.validation.Properties, function (validation, key) {
                        if (validation.Property === propertyName && validation.ClassName === system.validations.ClassName) {
                            var message;
                            if (input.is('div')) {
                                message = system.validations.checkRules(validation.Rules, propertyName, input.find('input[type=radio]:checked').val());
                            } else if (input.is('date-input') || input.hasClass('date-input')) {
                                message = system.validations.checkRules(validation.Rules, propertyName, angular.element(element[0]).find('span.date').find('input').val());
                            } else if (input.is('mvba-multi-select')) {
                                message = system.validations.checkRules(validation.Rules, propertyName, angular.element(element[0]).find('select.selected_options').find('option').length === 0 ? null : '1');
                            } else {
                                message = system.validations.checkRules(validation.Rules, propertyName, input.val());
                            }
                            if (message.length > 0) {
                                hasAnyErrors = true;
                                errorBlock.text(message);
                                element.addClass('has-error');
                                if (input.is('mvba-multi-select')) {
                                    angular.element(element[0]).find('.multi-select-element').addClass('multi-select-error');
                                }
                            }
                        }
                    });
                    return hasAnyErrors;
                }
            }
        }
    });