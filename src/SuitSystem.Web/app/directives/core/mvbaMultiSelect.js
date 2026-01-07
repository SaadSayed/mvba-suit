angular.module("directives.common")
    .controller("mvbaMultiSelectCtrl", function ($scope) {
        $scope.addSelected = function () {
            if (system.utilities.isUndefinedOrNull($scope.selectedOptions)) {
                $scope.selectedOptions = [];
            }
            angular.forEach($scope.addSelectedOptions, function (value) {
                $scope.selectedOptions.push(value);
                var index = $scope.availableOptions.indexOf(value);
                $scope.availableOptions.splice(index, 1);
            });
            $scope.addSelectedOptions = [];
            $scope.sortLists();
            $scope.onChange();
        };

        $scope.addAll = function () {
            if (system.utilities.isUndefinedOrNull($scope.selectedOptions)) {
                $scope.selectedOptions = [];
            }
            angular.forEach($scope.availableOptions, function (value) {
                $scope.selectedOptions.push(value);
            });
            $scope.addSelectedOptions = [];
            $scope.availableOptions.splice(0, $scope.availableOptions.length);
            $scope.sortLists();
            $scope.onChange();
        };

        $scope.removeSelected = function () {
            if (system.utilities.isUndefinedOrNull($scope.availableOptions)) {
                $scope.availableOptions = [];
            }
            angular.forEach($scope.removeSelectedOptions, function (value) {
                $scope.availableOptions.unshift(value);
                var index = $scope.selectedOptions.indexOf(value);
                $scope.selectedOptions.splice(index, 1);
            });
            $scope.removeSelectedOptions = [];
            $scope.sortLists();
            $scope.onChange();
        };

        $scope.removeAll = function () {
            if (system.utilities.isUndefinedOrNull($scope.availableOptions)) {
                $scope.availableOptions = [];
            }
            angular.forEach($scope.selectedOptions, function (value) {
                $scope.availableOptions.unshift(value);
            });
            $scope.removeSelectedOptions = [];
            $scope.selectedOptions.splice(0, $scope.selectedOptions.length);
            $scope.sortLists();
            $scope.onChange();
        };

        $scope.sortLists = function () {
            $scope.availableOptions =underscore.sortBy($scope.availableOptions, "OrderNumber");
            $scope.selectedOptions =underscore.sortBy($scope.selectedOptions, "OrderNumber");
        };
    })
    .directive("mvbaMultiSelect", function () {
        // add ng-model attribute to the calling template even though it is not used if you want validation
        return {
            restrict: "E",
            replace: true,
            templateUrl: 'directives/core/partials/mvbaMultiSelect.tpl.html?' + window.impactVersion,
            scope: {
                allOptions: "=",
                selectedOptions: "=",
                id: "=",
                displayValue: "=",
                label: "=",
                value: "=",
                onChange: "&",
                ngModel: "=",
                calss: "=",
                size: "=?"
            },
            controller: "mvbaMultiSelectCtrl",
            link: function(scope, element) {
                scope.$watch("selectedOptions",
                    function() {
                        if (scope.selectedOptions === undefined)
                            return;
                        if (angular.element(element[0]).parent().hasClass('has-error') &&
                            scope.selectedOptions.length > 0) {
                            angular.element(element[0]).parent().removeClass('has-error');
                            angular.element(element[0]).parent().find(".error-block").text("");
                            angular.element(element[0]).find('.multi-select-element').removeClass('multi-select-error');
                        }
                    });

                if (system.utilities.isUndefinedOrNullOrEmpty(scope.size)) {
                    scope.width = '300px';
                } else if (scope.size === 'sm') {
                    scope.width = '220px';
                }

                scope.$watch("allOptions",
                    function() {
                        if (scope.allOptions === undefined)
                            return;
                        var allOptionsLength = scope.allOptions.length;
                        for (var i = 0; i < allOptionsLength; i++) {
                            scope.allOptions[i].OrderNumber = i + 1;
                        }
                        scope.availableOptions = [];
                        if (scope.selectedOptions === undefined) {
                            scope.selectedOptions = [];
                        }
                        var selectedOptionsLength = scope.selectedOptions.length;
                        underscore.find(scope.allOptions,
                            function(option) {
                                var found = false;
                                for (var j = 0; j < selectedOptionsLength; j++) {
                                    if (scope.selectedOptions[j][scope.value] === option[scope.value]) {
                                        scope.selectedOptions[j].OrderNumber = option.OrderNumber;
                                        found = true;
                                        break;
                                    }
                                }
                                if (!found) {
                                    scope.availableOptions.push(option);
                                }
                                if (scope.selectedOptions.length > 0) {
                                    scope.onChange();
                                }
                            });
                    });
            }
        };
    });