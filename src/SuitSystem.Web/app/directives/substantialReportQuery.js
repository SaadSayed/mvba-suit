    angular.module('directives.iMPACT')
    .controller('substantialReportQueryCtrl', function ($rootScope, $scope, queryService, mapper) {
        $scope.showIncludeAllAccountStatus = false;
        $scope.showExcludeAllAccountStatus = true;

        $scope.showIncludeAllPropertyTypes = false;
        $scope.showExcludeAllPropertyTypes = true;

        $scope.loadSubjurisdictions = function () {
            if ($scope.item.Jurisdiction.SelectedValue === null) {
                $scope.item.Subjurisdiction.Values = [];
                $scope.item.Subjurisdiction.SelectedValues = [];
                return;
            }
            var data = {
                Jurisdiction: mapper.formatServerSentData($scope.item.Jurisdiction) // clear ddl list values
            };
            queryService.post($scope, '/SubstantialList/LoadSubjurisdictions/', data).then(function (response) {
                $scope.item.Subjurisdiction = response;
            });
        };

        $scope.updateTriState = function(hold) {
            $scope.triState(hold);

            var anyExcluded = false;
            var anyRequired = false;
            var anyIncluded = false;

            angular.forEach($scope.item.CaseActivity, function (item) {
                anyExcluded |= item.shape === 'dash';
                anyRequired |= item.shape === 'checked';
                anyIncluded |= item.shape === undefined || item.shape === 'empty';
            });

            angular.forEach($scope.item.Holds, function (hold) {
                anyExcluded |= hold.shape === 'dash';
                anyRequired |= hold.shape === 'checked';
                anyIncluded |= hold.shape === undefined || hold.shape === 'empty';
            });

            angular.forEach($scope.item.TaxRecords, function (item) {
                anyExcluded |= item.shape === 'dash';
                anyRequired |= item.shape === 'checked';
                anyIncluded |= item.shape === undefined || item.shape === 'empty';
            });

            $scope.showIncludeAllAccountStatus = anyExcluded || anyRequired;
            $scope.showExcludeAllAccountStatus = anyRequired || anyIncluded;
        };

        $scope.triState = function (item) {
            if (system.utilities.isUndefinedOrNull(item)) {
                return;
            }
            // shape is our own property and has no external meaning

            if (item.shape === 'checked') { // was required
                // switch to include
                item.shape = 'empty';
                item.Selected = false;
                item.Required = false;
            } else if (item.shape === 'dash') { // was exclude
                // switch to required
                item.shape = 'checked';
                item.Selected = true;
                item.Required = true;
            } else { // was include
                // switch to exclude, this is the first click so that it works like previous interface
                item.shape = 'dash';
                item.Selected = true;
                item.Required = false;
            }
        };

        $scope.togglePropertyType = function (item) {
            var anyExcluded = false;
            var anyIncluded = false;

            item.Selected = !item.Selected;
            angular.forEach($scope.item.PropertyTypes,
                function(item) {
                    anyExcluded |= !item.Selected;
                    anyIncluded |= item.Selected;
                });

            $scope.showIncludeAllPropertyTypes = anyExcluded;
            $scope.showExcludeAllPropertyTypes = anyIncluded;
        };

        $scope.includeAllPropertyTypes = function () {
            angular.forEach($scope.item.PropertyTypes, function (propertyType) {
                propertyType.Selected = true;
            });

            $scope.showExcludeAllPropertyTypes = true;
            $scope.showIncludeAllPropertyTypes = false;
        };

        $scope.excludeAllPropertyTypes = function () {
            angular.forEach($scope.item.PropertyTypes, function (propertyType) {
                propertyType.Selected = false;
            });

            $scope.showExcludeAllPropertyTypes = false;
            $scope.showIncludeAllPropertyTypes = true;
        };

        $scope.excludeAllAccountStatus = function () {

            angular.forEach($scope.item.CaseActivity, function (item) {
                item.shape = 'empty'; // force it to empty so it ends up excluded
                $scope.triState(item);
            });

            angular.forEach($scope.item.Holds, function (hold) {
                hold.shape = 'empty'; // force it to empty so it ends up excluded
                $scope.triState(hold);
            });

            angular.forEach($scope.item.TaxRecords, function (item) {
                item.shape = 'empty'; // force it to empty so it ends up excluded
                $scope.triState(item);
            });

            $scope.item.Insolvents.shape = 'empty'; // force it to empty so it ends up excluded
            $scope.triState($scope.item.Insolvents);

            $scope.showExcludeAllAccountStatus = !$scope.showExcludeAllAccountStatus;
            $scope.showIncludeAllAccountStatus = !$scope.showExcludeAllAccountStatus;
        };

        $scope.includeAllAccountStatus = function () {
            angular.forEach($scope.item.CaseActivity, function (item) {
                item.shape = 'checked'; // force it to checked so it ends up included
                $scope.triState(item);
            });

            angular.forEach($scope.item.Holds, function (hold) {
                hold.shape = 'checked'; // force it to checked so it ends up included
                $scope.triState(hold);
            });

            angular.forEach($scope.item.TaxRecords, function (item) {
                item.shape = 'checked'; // force it to checked so it ends up included
                $scope.triState(item);
            });

            $scope.item.Insolvents.shape = 'checked'; // force it to checked so it ends up included
            $scope.triState($scope.item.Insolvents);

            $scope.showIncludeAllAccountStatus = !$scope.showIncludeAllAccountStatus;
            $scope.showExcludeAllAccountStatus = !$scope.showIncludeAllAccountStatus;
        };

        $scope.updateSort = function (item) {
            if (system.utilities.isUndefinedOrNull(item)) {
                return false;
            }
            if (item.ReportBy === 'ReportByOwner' && item.SortBy === 'SortByAccountNumber') {
                item.SortBy = 'SortByTotalDueDesc';
            }
            return item.ReportBy === 'ReportByAccount';
        };

        $scope.disableRange = function(value) {
            var disableRange = system.utilities.isUndefinedOrNullOrEmpty(value) ||
                system.utilities.isUndefinedOrNullOrEmpty(value.Key);
            if (disableRange && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                $scope.item.RangeFrom = null;
                $scope.item.RangeTo = null;
            }
            return disableRange;
        };
    })
    .directive('substantialReportQuery', function () {
        return {
            restrict: 'EA',
            scope: false,
            templateUrl: function() {
                return '/app/directives/partials/substantialReportQuery.tpl.html?' + window.impactVersion;
            },
            controller: 'substantialReportQueryCtrl'
        };
        })
        .directive('ngIndeterminate', function ($compile) {
        // this affects the shape of the checkbox by setting the attribute 'indeterminate'. When true, the check box contains a dash.
        return {
            restrict: 'A',
            link: function (scope, element, attributes) {
                scope.$watch(attributes['ngIndeterminate'], function (value) {
                    element.prop('indeterminate', !!value);
                });
            }
        };
    });