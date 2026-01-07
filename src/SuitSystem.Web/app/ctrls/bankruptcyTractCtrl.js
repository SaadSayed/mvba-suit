(function () {
    var editBankruptcyTract = function ($scope, $routeParams, flash, navigate, $window, editService, queryService, saveService, deleteService, deactivateService) {
        $scope.controls = {};
        $scope.edit = false;
        $scope.bankruptcyCaseId = $routeParams.bankruptcyCaseId;

        var url = '/BankruptcyTract/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Bankruptcy Tract');

        $scope.saveTract = function () {
            saveService.updateItemAndReload($scope, '/BankruptcyTract/Update');
        };

        $scope.deleteTract = function () {
            deleteService.deleteItem($scope, '/BankruptcyTract/Delete', '/bankruptcy/'+$scope.bankruptcyCaseId);
        };

        $scope.deactivateTract = function () {
            deactivateService.deactivateItem($scope, '/BankruptcyTract/Deactivate');
        };

        $scope.reactivateTract = function () {
            deactivateService.reactivateItem($scope, '/BankruptcyTract/Reactivate');
        };

        $scope.canSplitTract = function () {
            var accountNumbers = underscore.pluck($scope.item.PropertyAccounts, 'AccountNumber');
            var uniqueNumbers = accountNumbers.filter(function (x, i, ar) {
                return ar.indexOf(x) === i;
            });
            return uniqueNumbers.length >= 2;
        };
    };

    var newBankruptcyTract = function ($scope, $routeParams, flash, $window, editService, queryService, saveService) {
        $scope.bankruptcyCaseId = $routeParams.bankruptcyCaseId;

        var url = '/BankruptcyTract/New/' + $scope.bankruptcyCaseId;
        editService.getItem($scope, url, 'New Bankruptcy Tract');

        $scope.saveTract = function () {
            saveService.createItem($scope, '/BankruptcyTract/Save', 'bankruptcyTract', function (response) {
                return '/bankruptcyTract/' + $scope.bankruptcyCaseId + '/' + response.Id + '/edit';
            });
        };

        $scope.convertBatchPropertyAccount = function(enterprisePropertyAccountId) {
            var data = {
                CaseId: $scope.item.CaseId,
                EnterprisePropertyAccountId: enterprisePropertyAccountId
            };
            queryService.post2($scope, '/BankruptcyTract/PopulateTract', data, function(response) {
                $scope.item = response;
                $scope.controls.closeModal();
            });
        };

        $scope.convertBatchPropertyAccountFromList = function() {
            $scope.convertBatchPropertyAccount($scope.item.BatchJurisdiction.SelectedValue.Key);
        };

        $scope.convertBatchPropertyAccountFromSearch = function() {
            if ($scope.controls.EnterprisePropertyAccountIds.length === 1) {
                $scope.convertBatchPropertyAccount($scope.controls.EnterprisePropertyAccountIds[0]);
            } else {
                var data = {
                    CaseId: $scope.item.CaseId,
                    EnterprisePropertyAccountIds: $scope.controls.EnterprisePropertyAccountIds
                };
                queryService.post2($scope, '/BankruptcyTract/CreateTracts', data, function(response) {
                    $scope.controls.closeModal();
                    // change this to use navigate when the Bankruptcy Case details page is converted to angular
                    $window.location.href = '/#/bankruptcy/'+$scope.bankruptcyCaseId;
                    // flash.onRedirect(response);
                });
            }
        };
    };

    var mergeBankruptcyTracts = function ($scope, $routeParams, title, mapper, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.caseType = 'bankruptcy';
        $scope.caseTitle = 'Bankruptcy Case';
        $scope.tractType = 'bankruptcyTract';
        $scope.propertyAccountType = 'bankruptcyPropertyAccount';

        title.set('Merge Bankruptcy Tracts');
        $scope.searchFilter = function (tract) {
            return listService.searchItem($scope, tract);
        };

        queryService.get($scope, '/BankruptcyTract/ListCaseAccounts/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.isBankruptcy = response.IsBankruptcy;
        });

        $scope.sort = {
            column: "TractNumber",
            descending: false
        };

        $scope.getSelectedAccounts = function () {
            var data = {
                Id: $scope.caseId,
                ItemIds: []
            };

            $scope.filteredItems.filter(function (item) {
                if (item.Selected) {
                    data.ItemIds.push(item.Id);
                }
            });
            return data;
        };

        $scope.atleastTwoSelected = function () {
            var selected = 0;
            var accountNumbers = [];
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.filteredItems)) {
                $scope.filteredItems.filter(function (item) {
                    if (item.Selected) {
                        selected = selected + 1;
                        accountNumbers.push(item.AccountNumber);
                    }
                });
            }
            if (selected > 1) {
                var unique = accountNumbers.filter(function (item, i, ar) {
                    return ar.indexOf(item) === i;
                });
                return unique.length >= 2;
            }
            return false;
        };

        $scope.updateDuplicateAccountNumber = function (item) {
            var duplicates = underscore.filter($scope.items, function (x) {
                if (x.AccountNumber === item.AccountNumber) {
                    return true;
                } else if (system.utilities.isNotUndefinedOrNullOrEmpty(x.AccountNumber) && system.utilities.isNotUndefinedOrNullOrEmpty(item.AccountNumber)) {
                    return x.AccountNumber.replace(/^0+/, '') === item.AccountNumber.replace(/^0+/, '');
                }
            });
            underscore.each(duplicates, function (value) {
                value.Selected = item.Selected;
            });
        };

        $scope.selectOptionsForMergedTract = function () {
            var data = $scope.getSelectedAccounts();
            queryService.post2($scope, '/BankruptcyTract/SelectOptionsForTractsMerge', data, function (response) {
                $scope.mergedTract = response;
            });
        };

        $scope.mergeTracts = function () {
            var data = $scope.getSelectedAccounts();
            if (!system.utilities.isUndefinedOrNull($scope.mergedTract)) {
                var tract = mapper.formatServerSentData($scope.mergedTract);
                data.LegalDescription = tract.LegalDescription.SelectedValue.Key;
                data.DeedReference = tract.DeedReference;
                data.MarketValue = tract.MarketValue;

                queryService.post2($scope, '/BankruptcyTract/Merge', data, function (response) {
                    system.utilities.closeModal('mergeTractModal');
                    $scope.items = response.Items;
                });
            }
        };
    };

    var sortBankruptcyTracts = function ($scope, $routeParams, title, mapper, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.caseType = 'bankruptcy';
        $scope.caseTitle = 'Bankruptcy Case';
        $scope.tractType = 'bankruptcyTract';

        title.set('Order Bankruptcy Tracts');
        $scope.searchFilter = function (tract) {
            return listService.searchItem($scope, tract);
        };

        queryService.get($scope, '/BankruptcyTract/List/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.itemId = $scope.caseId;
            $scope.itemKeys = system.sortable.getItemIds(response.Items);
        });

        $scope.sortUrl = "/BankruptcyTract/Sort";
    };

    var splitBankruptcyTract = function ($scope, $routeParams, title, mapper, listService, queryService) {
        $scope.tractId = $routeParams.id;
        $scope.caseId = $routeParams.caseId;
        $scope.splitTract = true;
        $scope.caseType = 'bankruptcy';
        $scope.caseTitle = 'Bankruptcy Case';
        $scope.tractType = 'bankruptcyTract';
        $scope.tractTitle = 'Bankruptcy Tract';
        $scope.propertyAccountType = 'bankruptcyPropertyAccount';

        title.set('Split Bankruptcy Tract');

        $scope.searchFilter = function (propertyAccount) {
            return listService.searchItem($scope, propertyAccount);
        };

        $scope.showAccounts = function () {
            queryService.get($scope, '/BankruptcyTract/ListTractAccounts/' + $scope.tractId).then(function (response) {
                $scope.tractNumber = response.TractNumber;
                $scope.accountNumber = response.AccountNumber;
                $scope.isDeactivated = response.IsDeactivated;
                $scope.items = response.Items;
            });
        };

        $scope.showAccounts();

        $scope.sort = {
            column: "AccountNumber",
            descending: false
        };

        $scope.getSelectedAccounts = function () {
            var data = {
                Id: $scope.tractId,
                ItemIds: []
            };

            $scope.filteredItems.filter(function (item) {
                if (item.Selected) {
                    data.ItemIds.push(item.Id);
                }
            });
            return data;
        };

        $scope.canSplitTract = function () {
            var accountNumbers = underscore.pluck($scope.items, 'AccountNumber');
            var uniqueNumbers = accountNumbers.filter(function (x, i, ar) {
                return ar.indexOf(x) === i;
            });
            return uniqueNumbers.length >= 2;
        };

        $scope.updateDuplicateAccountNumber = function (item) {
            var duplicates = underscore.filter($scope.items, function (x) {
                return x.AccountNumber === item.AccountNumber;
            });
            underscore.each(duplicates, function (value) {
                value.Selected = item.Selected;
            });
        };

        $scope.splitTracts = function () {
            var data = $scope.getSelectedAccounts();
            queryService.post2($scope, '/BankruptcyTract/Split', data, function (response) {
                $scope.splitTract = false;
                $scope.items = response.Items;
            });
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('BankruptcyTractEditCtrl', editBankruptcyTract)
        .controller('BankruptcyTractNewCtrl', newBankruptcyTract)
        .controller('BankruptcyTractsMergeCtrl', mergeBankruptcyTracts)
        .controller('BankruptcyTractsSortCtrl', sortBankruptcyTracts)
        .controller('BankruptcyTractSplitCtrl', splitBankruptcyTract);
})();