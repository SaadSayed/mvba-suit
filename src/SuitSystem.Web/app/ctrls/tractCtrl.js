(function () {
    var editTract = function ($scope, $routeParams, flash, navigate, $window, editService, queryService, saveService, deleteService, deactivateService) {
        $scope.controls = {};
        $scope.edit = false;
        $scope.caseId = $routeParams.caseId;
        $scope.from = $routeParams.from;
        $scope.defendantId = $routeParams.defendantId;

        var url = '/Tract/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Tract');

        $scope.saveTract = function () {
            saveService.updateItemAndReload($scope, '/Tract/Update');
        };

        $scope.deleteTract = function () {
            deleteService.deleteItem($scope, '/Tract/Delete', 'suitCase/' + $scope.caseId);
        };

        $scope.addNewCoPlaintiff = function () {
            if ($scope.item.HasJudgment) {
                flash.onEvent($scope.item.NoNewCoPlaintiffAlert);
            } else {
                $window.location.href = '/#/tractCoPlaintiff/' + $scope.item.CaseId + '/' + $scope.item.Id +'/new';
            }
        };

        $scope.canSplitTract = function () {
            var accountNumbers = underscore.pluck($scope.item.PropertyAccounts, 'AccountNumber');
            var uniqueNumbers = accountNumbers.filter(function (x, i, ar) {
                return ar.indexOf(x) === i;
            });
            return uniqueNumbers.length >= 2;
        };

        $scope.deactivateTract = function () {
            deactivateService.deactivateItem($scope, '/Tract/Deactivate');
        };

        $scope.reactivateTract = function () {
            deactivateService.reactivateItem($scope, '/Tract/Reactivate');
        };
    };

    var newTract = function ($scope, $routeParams, flash, navigate, editService, queryService, saveService) {
        $scope.caseId = $routeParams.caseId;

        var url = '/Tract/New/' + $scope.caseId;
        editService.getItem($scope, url, 'New Tract');

        $scope.saveTract = function () {
            saveService.createItem($scope, '/Tract/Save', 'tract', function (response) {
                return '/tract/' + $scope.caseId + '/' + response.Id + '/edit';
            });
        };

        $scope.convertBatchPropertyAccount = function (enterprisePropertyAccountId) {
            var data = {
                CaseId: $scope.caseId,
                EnterprisePropertyAccountId: enterprisePropertyAccountId
            };
            queryService.post2($scope, '/Tract/PopulateTract', data, function (response) {
                $scope.item = response;
                $scope.controls.closeModal();
            });
        };

        $scope.convertBatchPropertyAccountFromList = function () {
            $scope.convertBatchPropertyAccount($scope.item.BatchJurisdiction.SelectedValue.Key);
        };

        $scope.convertBatchPropertyAccountFromSearch = function () {
            if ($scope.controls.EnterprisePropertyAccountIds.length === 1) {
                $scope.convertBatchPropertyAccount($scope.controls.EnterprisePropertyAccountIds[0]);
            } else {
                var data = {
                    CaseId: $scope.caseId,
                    EnterprisePropertyAccountIds: $scope.controls.EnterprisePropertyAccountIds
                };
                queryService.post2($scope, '/Tract/CreateTracts', data, function (response) {
                    $scope.controls.closeModal();
                    navigate.toUrl('suitCase/' + $scope.caseId);
                    flash.onRedirect(response);
                });
            }
        };
    };

    var mergeTracts = function ($scope, $routeParams, title, mapper, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.caseType = 'suitCase';
        $scope.caseTitle = 'Case';
        $scope.tractType = 'tract';
        $scope.propertyAccountType = 'tractPropertyAccount';
        $scope.selectAllPropertyAccounts = false;
        
        title.set('Merge Tracts');
        $scope.searchFilter = function (tract) {
            return listService.searchItem($scope, tract);
        };

        queryService.get($scope, '/Tract/ListCaseAccounts/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.isBankruptcy = false;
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
                        accountNumbers.push(item.AccountNumber+"_"+item.TractNumber);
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
            queryService.post2($scope, '/Tract/SelectOptionsForTractsMerge', data, function (response) {
                $scope.mergedTract = response;
            });
        };

        $scope.mergeTracts = function () {
            var data = $scope.getSelectedAccounts();
            if (!system.utilities.isUndefinedOrNull($scope.mergedTract)) {
                var tract = mapper.formatServerSentData($scope.mergedTract);
                data.LegalDescription = tract.LegalDescription.SelectedValue.Key;
                data.DeedReference = tract.DeedReference.SelectedValue.Key;
                data.MarketValue = tract.MarketValue.SelectedValue.Key;

                queryService.post2($scope, '/Tract/Merge', data, function (response) {
                    system.utilities.closeModal('mergeTractModal');
                    $scope.items = response.Items;
                    $scope.selectAllPropertyAccounts = false;
                });
            }
        };
    };

    var sortTracts = function ($scope, $routeParams, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.caseType = 'suitCase';
        $scope.caseTitle = 'Case';
        $scope.tractType = 'tract';

        title.set('Order Tracts');
        $scope.searchFilter = function (tract) {
            return listService.searchItem($scope, tract);
        };

        queryService.get($scope, '/Tract/ListActive/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.itemId = $scope.caseId;
            $scope.itemKeys = system.sortable.getItemIds(response.Items);
        });

        $scope.sortUrl = "/Tract/Sort";
    };

    var deactivateTracts = function ($scope, $routeParams, flash, navigate, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.caseType = 'suitCase';
        $scope.caseTitle = 'Case';
        $scope.tractType = 'tract';

        title.set('Deactivate Tracts');
        $scope.searchFilter = function (tract) {
            return listService.searchItem($scope, tract);
        };

        queryService.get($scope, '/Tract/ListActive/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
        });

        $scope.deactivateSelectedTracts = function () {
            var data = {
                Id: $scope.caseId,
                ItemIds: underscore.pluck(underscore.filter($scope.items, function(x) { return x.Selected; }), 'Id')
            };
            queryService.post($scope, "/Case/DeactivateSelectedTracts", data).then(function (response) {
                flash.onRedirect(response);
                if (flash.isSuccess(response)) {
                    navigate.reload();
                }
            });
        };
    };

    var reactivateTracts = function ($scope, $routeParams, flash, navigate, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.caseType = 'suitCase';
        $scope.caseTitle = 'Case';
        $scope.tractType = 'tract';

        title.set('Reactivate Tracts');
        $scope.searchFilter = function (tract) {
            return listService.searchItem($scope, tract);
        };

        queryService.get($scope, '/Tract/ListInactive/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
        });

        $scope.reactivateSelectedTracts = function () {
            var data = {
                Id: $scope.caseId,
                ItemIds: underscore.pluck(underscore.filter($scope.items, function(x) { return x.Selected; }), 'Id')
            };
            queryService.post($scope, "/Case/ReactivateSelectedTracts", data).then(function (response) {
                flash.onRedirect(response);
                if (flash.isSuccess(response)) {
                    navigate.reload();
                }
            });
        };
    };

    var splitTracts = function ($scope, $routeParams, title, listService, queryService) {
        $scope.tractId = $routeParams.id;
        $scope.caseId = $routeParams.caseId;
        $scope.caseType = 'suitCase';
        $scope.tractType = 'tract';
        $scope.caseTitle = 'Case';
        $scope.tractTitle = 'Tract';
        $scope.propertyAccountType = 'tractPropertyAccount';
        $scope.splitTract = true;
        title.set('Split Tract');

        $scope.searchFilter = function (propertyAccount) {
            return listService.searchItem($scope, propertyAccount);
        };

        $scope.showAccounts = function () {
            queryService.get($scope, '/Tract/ListTractAccounts/' + $scope.tractId).then(function (response) {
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
            queryService.post2($scope, '/Tract/Split', data, function (response) {
                $scope.splitTract = false;
                $scope.items = response.Items;
            });
        };

        $scope.splitTractsAgain = function () {
            $scope.showAccounts();
            $scope.splitTract = true;
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('TractEditCtrl', editTract)
        .controller('TractNewCtrl', newTract)
        .controller('TractsMergeCtrl', mergeTracts)
        .controller('TractsSortCtrl', sortTracts)
        .controller('TractSplitCtrl', splitTracts)
        .controller('TractsDeactivateCtrl', deactivateTracts)
        .controller('TractsReactivateCtrl', reactivateTracts)
        ;
})();