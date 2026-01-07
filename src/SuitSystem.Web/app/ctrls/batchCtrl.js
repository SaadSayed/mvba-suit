(function () {
    var listBatches = function ($rootScope, $scope, title, ajax, listService, deleteService, queryService, batchService) {
        $scope.controls = {};
        $scope.items = [];
        title.set('Batches');

        $scope.searchFilter = function (batch) {
            return listService.searchItem($scope, batch);
        };

        $scope.sortList = function (data, after) {
            data.SearchTerm = $scope.searchTerm;
            queryService.post($scope, '/Batches/Sort', data).then(function (response) {
                if (!system.utilities.isUndefinedOrNullOrEmpty(response.Alert)) {
                    flash.onEvent(response.Alert);
                }
                $scope.items = response.Items;
                after();
            });
        };

        $scope.sort = {
            column: "CreatedBy",
            descending: true
        };

        queryService.get($scope, '/Batches/ListUsersForBatches', 'Batches').then(function (response) {
            $scope.AssignBatchesToUser = response;
            $scope.assignList = true;
        });

        $scope.parseBatchCreateDate = function (date) {
            return system.utilities.parseDate(date);
        };

        $scope.deleteBatches = function () {
            deleteService.deleteItemsAndUpdate($scope, '/Batches/DeleteMultipleBatches', function(response) {
                batchService.refreshBatches(response);
            });
        };

        $scope.$watch('Batch', function () {
            if ($rootScope.Batch !== undefined && $rootScope.Batch.AllBatches !== undefined) {
                $scope.items = $scope.Batch.AllBatches;
            }
        });
    };

    var editBatch = function ($scope, $routeParams, title, queryService, batchService, printService, dataLoadService, navigate, flash) {
        $scope.controls = {};
        var url = '/Batches/Edit/' + $routeParams.id;
        $scope.sortUrl = "/Batches/NormalizeDisplayOrderNumbers";
        $scope.itemIds = [];
        $scope.showContinueToCreateCase = false;
        $scope.edit = false;
        title.set('Edit Batch');
        $scope.PageNumber = 0;
        $scope.PageSize = 0;

        $scope.list = [];
        $scope.pageUrl = "/Batches/LoadAccounts/";

        $scope.editBatch = function () {
            $scope.edit = true;
        };

        $scope.cancel = function () {
            $scope.edit = false;
        };

        $scope.load = function (onSuccess) {
            queryService.get($scope, url).then(function(response) {
                if (flash.isError(response.Alert)) {
                    flash.onEvent(response.Alert);
                }
                $scope.item = response;
                $scope.itemId = $scope.item.Id;
                $scope.name = $scope.item.Name;
                $scope.list = $scope.item.PropertyAccounts;
                $scope.selectAll = false;
                $scope.itemKeys = system.sortable.getItemKeys($scope.item.PropertyAccounts);
                $scope.AssignBatchesToUser = $scope.item.AssignBatchesToUser;
                $scope.assignList = false;
                $scope.suitType = 'suit';
                if (onSuccess !== undefined) {
                    onSuccess();
                }
                if ($scope.item.HasPaging) {
                    $scope.loadAccounts();
                }
            });
        };

        $scope.loadAccounts = function() {
            $scope.list = [];
            var data = {
                Id: $scope.item.Id
            };
            $scope.$broadcast("search", // see $scope.$on("search" in page.js
                data, function (response) {
                    $scope.selectAll = false;
                    $scope.itemKeys = system.sortable.getItemKeys(response.List);
                    $scope.PageNumber = response.PageNumber;
                    $scope.PageSize = response.PageSize;
            });
        };

        $scope.load();

        $scope.calculateTaxes = function () {
            var data = {
                Key: $scope.item.Id,
                TaxCalculationMonth: $scope.item.TaxCalculationMonth.SelectedValue.Key,
                TaxCalculationYear: $scope.item.TaxCalculationYear,
                PageSize: $scope.PageSize,
                PageNumber: $scope.PageNumber,
                HasPaging: $scope.item.HasPaging
            };
            queryService.post($scope, '/Batches/CalculateTaxes', data).then(function (response) {
                if (!$scope.item.HasPaging) {
                    $scope.list = [];
                }
                $scope.list = response.PropertyAccounts;
                $("#selectAll_property_accounts").prop("checked", false); // otherwise page redraws with only select-all checked
            });
        };

        $scope.reload = function() {
            $scope.showContinueToCreateCase = false;
            navigate.reload();
        };

        $scope.saveBatch = function () {
            batchService.updateBatch($scope, '/Batches/Update');
        };

        $scope.deleteAccounts = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            data.BatchKey = $scope.item.Id;
            queryService.post($scope, '/Batches/DeleteAccounts', data).then(function (response) {
                if (flash.isSuccess(response)) {
                    $scope.list = underscore.reject($scope.list, function(account) {
                        if (account.Selected) {
                            return account;
                        }
                    });
                    $scope.load(function () {
                        flash.onEvent(response);
                    });
                } else {
                    flash.onEvent(response);
                }
            });
        };

        $scope.updateSuitType = function (suitType) {
            angular.forEach($scope.item.SuitTypes, function (value) {
                if (value.Key === suitType.Key) {
                    value.Selected = true;
                    $scope.suitType = value.Key;
                }
                else {
                    value.Selected = false;
                }
            });
        };

        $scope.afterCreateCase = function(response) {
            if (flash.isSuccess(response.Alert)) {
                navigate.toUrl('case/' + response.Id +'/edit');
                flash.onRedirect(response.Alert);
            }
            else {
                flash.onEvent(response.Alert);
            }
        };

        $scope.createCase = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            data.SuitType = $scope.suitType;
            queryService.post($scope, '/Batches/CreateCaseFromBatch', data).then(function (response) {
                system.utilities.closeModal('selectSuitType');
                if (flash.isWarning(response.Alert)) {
                    flash.onEvent(response.Alert);
                    $scope.showContinueToCreateCase = true;
                } else {
                    $scope.afterCreateCase(response);
                }
            });
        };

        $scope.continueToCreateCase = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            data.SuitType = $scope.suitType;
            queryService.post($scope, '/Batches/ContinueToCreateCaseFromBatch', data).then(function (response) {
                $scope.continueToCreateCase = false;
                $scope.afterCreateCase(response);
            });
        };

        $scope.addAccountsToBatch = function() {
            var data = {
                BatchKey: $scope.item.Id,
                EnterprisePropertyAccountIds: $scope.controls.EnterprisePropertyAccountIds
            };

            queryService.post($scope, '/Batches/AddToBatch', data).then(function (response) {
                if (flash.isSuccess(response.Alert)) {
                    $scope.load(function() {
                        $scope.controls.closeModal();
                        flash.onEvent(response.Alert);
                    });
                }
                else {
                    flash.onEvent(response.Alert);
                }
            });
        };

        $scope.downloadWorksheets = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            printService.printItem($scope, '/Batches/GenerateWorksheets', '/Batches/DownloadWorksheets', data);
        };

        $scope.downloadDelinquentTaxStatement = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            printService.printItem($scope, '/Batches/GenerateDelinquentTaxStatements', '/Batches/DownloadDelinquentTaxStatements', data);
        };

        $scope.downloadAccountList = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            printService.printItem($scope, '/Batches/GenerateAccountList', '/Batches/DownloadAccountList', data);
        };

        $scope.downloadAccountExport = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            printService.printItem($scope, '/Batches/GenerateAccountExport', '/Batches/DownloadAccountExport', data);
        };

        $scope.downloadMapout = function () {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            if (data.EnterprisePropertyAccountIds.length === 0) {
                $scope.list.filter(function (item) {
                    data.EnterprisePropertyAccountIds.push(item.EnterprisePropertyAccountId);
                });
            }
            printService.printItem($scope, '/SubstantialList/GenerateTaxRecordsInMapoutFormat', '/SubstantialList/DownloadTaxRecordsInMapoutFormat', data);
        };

        $scope.addAccountsToAnotherBatch = function(batch) {
            var data = batchService.getSelectedBatchPropertyAccounts($scope);
            data.BatchKey = batch.Key;

            queryService.post($scope, '/Batches/AddToBatch', data).then(function (response) {
                flash.onEvent(response.Alert);
                angular.forEach($scope.list, function (account) {
                    if (account.Selected) {
                        if (system.utilities.isUndefinedOrNullOrEmpty(account.Batches)) {
                            account.Batches = [];
                        }
                        var foundItem = underscore.find(account.Batches, function (batchName) {
                            return batchName === batch.Value;
                        });
                        if (foundItem === undefined) {
                            account.Batches.push(batch.Value);
                        }
                    }
                });
            });
        };

        $scope.anyAccountsChecked = function () {
            var data = $scope.getCheckedAccounts();
            return data.EnterprisePropertyAccountIds.length > 0;
        };

        $scope.getCheckedAccounts = function () {
            var data = {
                EnterprisePropertyAccountIds: []
            };
            if ($scope.item) {
                angular.forEach($scope.list,
                    function(account) {
                        if (account.Selected) { // account
                            data.EnterprisePropertyAccountIds.push(account.EnterprisePropertyAccountId);
                        }
                    });
            }
            return data;
        };
    };

    var newBatch = function ($scope, editService, batchService) {
        $scope.edit = true;
        $scope.new = true;
        editService.getItem($scope, '/Batches/New/', 'New Batch');
        $scope.saveBatch = function () {
            batchService.updateBatch($scope, '/Batches/Create', 'create');
        };
    };

    angular.module("iMPACT.Controllers")
        .controller("BatchesCtrl", listBatches)
        .controller("BatchNewCtrl", newBatch)
        .controller("BatchEditCtrl", editBatch);
})();