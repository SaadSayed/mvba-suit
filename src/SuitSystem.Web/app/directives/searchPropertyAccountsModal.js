angular.module('directives.iMPACT')
    .controller('searchPropertyAccountsModalCtrl', function ($scope, mapper, queryService, flash) {
        $scope.controls = {};
        $scope.list = [];
        $scope.pageUrl = "/Accounts/SearchAccountsWithTextToCreateCase/";

        var requestUrl = '/Accounts/Index';
        if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.caseId)) {
            $scope.pageUrl = "/Accounts/SearchAccountsToAddTract/";
            requestUrl = '/Tract/CaseJurisdictions/'+$scope.caseId;
        } else if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.tractId)) {
            $scope.pageUrl = "/Accounts/SearchAccountsToAddTractPropertyAccount/";
            requestUrl = '/TractPropertyAccount/TractJurisdictions/'+$scope.tractId;
        }
        queryService.post($scope, requestUrl, null).then(function (response) {
            $scope.request = response;
        });

        $scope.searchAccounts = function () {
            $scope.request.ReturnResultsMessage = '';
            $scope.list = [];
            var data = {
                JurisdictionKey: undefined,
                SearchAccountNumber: $scope.request.SearchAccountNumber,
                SearchGeoNumber: $scope.request.SearchGeoNumber,
                SearchName: $scope.request.SearchName,
                IncludeZeroDue: $scope.request.IncludeZeroDue,
                PageSize: $scope.request.PageSize,
                PageNumber: $scope.request.PageNumber
            };

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.request.Jurisdiction) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.request.Jurisdiction.SelectedValue)) {
                data.JurisdictionKey = $scope.request.Jurisdiction.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.tractId)) {
                data.TractId = $scope.request.TractId;
            }
            else if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.caseId)) {
                data.CaseId = $scope.request.CaseId;
            }
            else {
                data.TaxCalculationYear = $scope.request.TaxCalculationYear;
                if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.request.TaxCalculationMonth) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.request.TaxCalculationMonth.SelectedValue)) {
                    data.TaxCalculationMonth = $scope.request.TaxCalculationMonth.SelectedValue.Key;
                }
            }

            $scope.$broadcast("search", data,  // see $scope.$on("search" in page.js
                function (response) {  
                    if (!$scope.selectOne && $scope.uncheckSelectAll !== undefined) {
                        $scope.uncheckSelectAll();
                    }
                    flash.onEvent(response.Alert);
                    $scope.request.ReturnResultsMessage = response.ReturnResultsMessage;
            });
        };

        $scope.addAccounts = function () {
            var enterprisePropertyAccountIds = [];
            var list = $scope.list;

            list.filter(function (item) {
                if (item.Selected) {
                    enterprisePropertyAccountIds.push(item.EnterprisePropertyAccountId);
                }
            });
            $scope.controls.EnterprisePropertyAccountIds = enterprisePropertyAccountIds;
            $scope.updateFn();
        };

        $scope.clearSearch = function () {
            $scope.request.SearchName = '';
            $scope.request.SearchAccountNumber = '';
            $scope.request.SearchGeoNumber = '';
            $scope.request.IncludeZeroDue = false;
        };

        $scope.controls.closeModal = function () {
            $scope.clearSearch();
            system.utilities.closeModal('searchPropertyAccounts');
        };

        $scope.anySelected = function() {
            // if (!$scope.selectOne) {
            //     return false;
            // }
            return underscore.any($scope.list, function(i) { return i.Selected === true; });
        };

        $scope.get_delete_button_id = function(taxRecord, index) {
            return index;
        };
    })
    .directive('searchPropertyAccountsModal', function () {
        return {
            restrict: 'EA',
            replace: true,
            scope: {
                updateFn: '&updateFn',
                controls: '=',
                selectOne: '=?',
                tractId: '=?',
                caseId: '=?'
            },
            templateUrl: function() {
                return '/app/directives/partials/searchPropertyAccountsModal.tpl.html?' + window.impactVersion;
            },
            controller: 'searchPropertyAccountsModalCtrl',
            link: function(scope) {
                if (system.utilities.isUndefinedOrNullOrEmpty(scope.selectOne)) {
                    scope.selectOne = false;
                }
                angular.element('#searchPropertyAccounts').on('show.bs.modal',
                    function(e) {
                        scope.request.ReturnResultsMessage = '';
                        scope.list = [];
                        scope.$broadcast('resetCount');
                    });
            }
        };
    });
