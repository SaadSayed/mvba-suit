angular.module('directives.iMPACT')
    .controller('substantialReportFiltersCtrl', function ($rootScope, $scope, mapper) {

        $scope.filterAccounts = function () {
            var data = mapper.formatServerSentData($scope.item);
            $scope.list = [];
            $scope.$broadcast("search", data, // see $scope.$on("search" in page.js
                function (response) {
                    $scope.item.ShowFilters = response.ShowFilters;
                    $scope.item.FilterByHold = response.FilterByHold;
                    $scope.item.FilterBySubjurisdiction = response.FilterBySubjurisdiction;
                    $scope.item.FilterByPropertyType = response.FilterByPropertyType;
                    $scope.item.DataLoadDate = response.DataLoadDate;
                    $scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
            });
        };
    })
    .directive('substantialReportFilters', function () {
        return {
            restrict: 'EA',
            scope: false,
            templateUrl: function () {
                return '/app/directives/partials/substantialReportFilters.tpl.html?' + window.impactVersion;
            },
            controller: 'substantialReportFiltersCtrl'
        };
    });