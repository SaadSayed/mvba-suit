(function () {
    var editBankruptcyPropertyAccount = function ($scope, $routeParams, flash, navigate, editService, saveService, deleteService, deactivateService) {
        $scope.controls = {};
        $scope.edit = false;
        $scope.bankruptcyCaseId = $routeParams.bankruptcyCaseId;
        $scope.bankruptcyTractId = $routeParams.bankruptcyTractId;

        var url = '/BankruptcyPropertyAccount/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Bankruptcy Property Account');

        $scope.savePropertyAccount = function () {
            var data = {
                AccountNumber: $scope.item.AccountNumber,
                GeoNumber: $scope.item.GeoNumber,
                TractId: $scope.item.TractId,
                Id: $scope.item.Id,
                EnterprisePropertyAccountId: $scope.item.EnterprisePropertyAccountId,
                TaxRecords: $scope.item.TaxRecords,
                AddTaxRecords: $scope.item.AddTaxRecords
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue)) {
                data.JurisdictionKey = $scope.item.Jurisdiction.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.PropertyType) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.PropertyType.SelectedValue)) {
                data.PropertyTypeKey = $scope.item.PropertyType.SelectedValue.Key;
            }
            saveService.updateItemWithDataAndReload($scope, '/BankruptcyPropertyAccount/Update', data);
        };

        $scope.deleteBankruptcyPropertyAccount = function () {
            deleteService.deleteItem($scope, '/BankruptcyPropertyAccount/Delete', '/#/bankruptcyTract/'+ $scope.bankruptcyCaseId +'/'+ $scope.bankruptcyTractId +'/edit');
        };

        $scope.deactivateBankruptcyPropertyAccount = function () {
            deactivateService.deactivateItem($scope, '/BankruptcyPropertyAccount/Deactivate');
        };

        $scope.reactivateBankruptcyPropertyAccount = function () {
            deactivateService.reactivateItem($scope, '/BankruptcyPropertyAccount/Reactivate');
        };

        $scope.saveEstimatedTaxes = function () {
            saveService.updateItemWithDataAndReload($scope, '/BankruptcyPropertyAccount/SaveEstimatedTaxes', $scope.item.Request);
        };
    };

    var newBankruptcyPropertyAccount = function ($scope, $routeParams, flash, navigate, editService, queryService, saveService) {
        $scope.bankruptcyCaseId = $routeParams.bankruptcyCaseId;
        $scope.bankruptcyTractId = $routeParams.bankruptcyTractId;

        var url = '/BankruptcyPropertyAccount/New/' + $scope.bankruptcyTractId;
        editService.getItem($scope, url, 'New Bankruptcy Property Account');

        $scope.savePropertyAccount = function () {
            var data = {
                AccountNumber: $scope.item.AccountNumber,
                GeoNumber: $scope.item.GeoNumber,
                TractId: $scope.item.TractId,
                EnterprisePropertyAccountId: $scope.item.EnterprisePropertyAccountId
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue)) {
                data.JurisdictionKey = $scope.item.Jurisdiction.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.PropertyType) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.PropertyType.SelectedValue)) {
                data.PropertyTypeKey = $scope.item.PropertyType.SelectedValue.Key;
            }
            saveService.createItemWithData($scope, '/BankruptcyPropertyAccount/Save', data, 'bankruptcyPropertyAccount', function (response) {
                return '/bankruptcyPropertyAccount/' + $scope.bankruptcyCaseId + '/' + $scope.bankruptcyTractId + '/' + response.Id + '/edit';
            });
        };

        $scope.convertBatchPropertyAccount = function(enterprisePropertyAccountId) {
            var data = {
                TractId: $scope.item.TractId,
                EnterprisePropertyAccountId: enterprisePropertyAccountId
            };
            queryService.post2($scope,
                '/BankruptcyPropertyAccount/PopulatePropertyAccount',
                data,
                function(response) {
                    $scope.item = response;
                    $scope.controls.closeModal();
                });
        };

        $scope.convertBatchPropertyAccountFromList = function() {
            $scope.convertBatchPropertyAccount($scope.item.BatchJurisdiction.SelectedValue.Key);
        };

        $scope.convertBatchPropertyAccountFromSearch = function() {
            if ($scope.controls.EnterprisePropertyAccountIds.length > 0) {
                $scope.convertBatchPropertyAccount($scope.controls.EnterprisePropertyAccountIds[0]);
            }
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('BankruptcyPropertyAccountEditCtrl', editBankruptcyPropertyAccount)
        .controller('BankruptcyPropertyAccountNewCtrl', newBankruptcyPropertyAccount);
})();