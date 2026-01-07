(function () {
    var substantialList = function ($scope, queryService, substantialListService, title, mapper, printService, flash, $window) {
        $scope.controls = {};


        queryService.get($scope, '/SubstantialList/Index').then(function (response) {
            title.set('Substantial List');
            $scope.item = response;
            var results = system.utilities.updateBandRows($scope.item.Holds.length, 3);
            $scope.rows = results.rows;
            $scope.remaining = results.remaining;
            $scope.lastRow = results.lastRow;
        });

        $scope.pageUrl = "/SubstantialList/Search/";
        $scope.list = [];

        $scope.downloadPropertyOwnerDocumentModal = function () {
            substantialListService.downloadPropertyOwner($scope);
        };

        $scope.downloadSelectedToWord = function () {
            $scope.item.EnterprisePropertyAccountIds = $scope.getCheckedAccounts().EnterprisePropertyAccountIds;
            substantialListService.downloadSubstantialList($scope);
        };

        $scope.downloadSelectedOwnerAccountsToWord = function () {
            $scope.item.EnterprisePropertyAccountIds = $scope.getCheckedAccounts().EnterprisePropertyAccountIds;
            substantialListService.downloadSubstantialList($scope);
        };

        $scope.downloadAccountExport = function() {
            $scope.item.EnterprisePropertyAccountIds = $scope.getCheckedAccounts().EnterprisePropertyAccountIds;
            substantialListService.downloadAccountExport($scope);
        };

        $scope.resetProcessing = function () {
            substantialListService.cancelDownload($scope);
        };

        $scope.downloadSubstantialList = function () {
            substantialListService.downloadSubstantialList($scope);
        };
        
        $scope.suitType = 'suit';
        $scope.reload = function () {
            $scope.showContinueToCreateCase = false;
            navigate.reload();
        };

        $scope.createCase = function () {
            var data = {
                SuitType: $scope.suitType,
                EnterprisePropertyAccountIds: $scope.getCheckedAccounts().EnterprisePropertyAccountIds
            };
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
            var data = {
                SuitType: $scope.suitType,
                EnterprisePropertyAccountIds: $scope.getCheckedAccounts().EnterprisePropertyAccountIds
            };
            queryService.post($scope, '/Batches/ContinueToCreateCaseFromBatch', data).then(function (response) {
                $scope.continueToCreateCase = false;
                $scope.afterCreateCase(response);
            });
        };

        $scope.afterCreateCase = function (response) {
            if (flash.isSuccess(response.Alert)) {
                $window.location.href = '/#/case/' + response.Id + '/edit';
            }
            else {
                flash.onEvent(response.Alert);
            }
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

        $scope.downloadWorksheets = function () {
            var data = {
                EnterprisePropertyAccountIds: $scope.getCheckedAccounts().EnterprisePropertyAccountIds,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth.SelectedValue)) {
                data.TaxCalculationMonthId = $scope.item.TaxCalculationMonth.SelectedValue.Key;
            }
            printService.printItem($scope, '/Batches/GenerateWorksheets', '/Batches/DownloadWorksheets', data);
        };

        $scope.searchAccounts = function () {
            substantialListService.resetReport($scope);
            substantialListService.searchPropertyAccounts($scope);
        };

        $scope.anyAccountsChecked = function () {
            var data = $scope.getCheckedAccounts();
            return data.EnterprisePropertyAccountIds.length > 0;
        };

        $scope.getCheckedAccounts = function () {
            var data = {
                EnterprisePropertyAccountIds: []
            };
            angular.forEach($scope.list,
                function (accountOrOwner) {
                    if (system.utilities.isNotUndefinedOrNullOrEmpty(accountOrOwner.PropertyAccounts)) { // owner
                        angular.forEach(accountOrOwner.PropertyAccounts,
                            function(account) {
                                if (account.Selected) {
                                    data.EnterprisePropertyAccountIds.push(account.EnterprisePropertyAccountId);
                                }
                            });
                    }
                    else if (accountOrOwner.Selected) { // account
                        data.EnterprisePropertyAccountIds.push(accountOrOwner.EnterprisePropertyAccountId);
                    }
                });

            return data;
        };

        $scope.clearResults = function () {
            substantialListService.clearResults($scope);
        };

        $scope.isJurisdictionSelected = function() {
            return system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue.Key);
        };

        $scope.downloadDDL = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/SubstantialList/GenerateDDL', '/SubstantialList/DownloadDDL', data);
        };

        $scope.downloadTaxRecords = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/SubstantialList/GenerateTaxRecords', '/SubstantialList/DownloadTaxRecords', data);
        };

        $scope.downloadMapout = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.printItem($scope, '/SubstantialList/GenerateTaxRecordsInMapoutFormat', '/SubstantialList/DownloadTaxRecordsInMapoutFormat', data);
        };

        $scope.downloadSelectedDelinquentTaxStatement = function () {
            var data = {
                EnterprisePropertyAccountIds: $scope.getCheckedAccounts().EnterprisePropertyAccountIds,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth.SelectedValue)) {
                data.TaxCalculationMonthId = $scope.item.TaxCalculationMonth.SelectedValue.Key;
            }
            printService.printItem($scope, '/Batches/GenerateDelinquentTaxStatements', '/Batches/DownloadDelinquentTaxStatements', data);
        };

    };

    // This is the substantial list page for a selected owner.
    var substantialListOwner = function ($scope, $routeParams, queryService, substantialListService, printService, title) {
        $scope.pageUrl = "/SubstantialList/Search/";
        $scope.list = [];

        var url = '/SubstantialList/OwnerRequest/' + $routeParams.ownerKey;
        queryService.get($scope, url).then(function (response) {
            title.set('Substantial List');
            $scope.item = response;
            substantialListService.broadcastSearch($scope);
        });

        $scope.resetProcessing = function () {
            substantialListService.cancelDownload($scope);
        };

        $scope.getCheckedAccounts = function () {
            var data = {
                EnterprisePropertyAccountIds: []
            };
            angular.forEach($scope.list,
                function (accountOrOwner) {
                    if (accountOrOwner.Selected) {
                        data.EnterprisePropertyAccountIds.push(accountOrOwner.EnterprisePropertyAccountId);
                    }
                });
            return data;
        };

        $scope.downloadSelectedToWord = function () {
            $scope.item.EnterprisePropertyAccountIds = $scope.getCheckedAccounts().EnterprisePropertyAccountIds;
            substantialListService.downloadSubstantialList($scope);
        };

        $scope.downloadAccountExport = function() {
            $scope.item.EnterprisePropertyAccountIds = $scope.getCheckedAccounts().EnterprisePropertyAccountIds;
            substantialListService.downloadAccountExport($scope);
        };

        $scope.downloadSubstantialList = function () {
            $scope.item.EnterprisePropertyAccountIds = [];
            substantialListService.downloadSubstantialList($scope);
        };

        $scope.downloadWorksheets = function () {
            var data = {
                EnterprisePropertyAccountIds: $scope.getCheckedAccounts().EnterprisePropertyAccountIds,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth.SelectedValue)) {
                data.TaxCalculationMonthId = $scope.item.TaxCalculationMonth.SelectedValue.Key;
            }
            printService.printItem($scope, '/Batches/GenerateWorksheets', '/Batches/DownloadWorksheets', data);
        };

        $scope.downloadSelectedDelinquentTaxStatement = function () {
            var data = {
                EnterprisePropertyAccountIds: $scope.getCheckedAccounts().EnterprisePropertyAccountIds,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth.SelectedValue)) {
                data.TaxCalculationMonthId = $scope.item.TaxCalculationMonth.SelectedValue.Key;
            }
            printService.printItem($scope, '/Batches/GenerateDelinquentTaxStatements', '/Batches/DownloadDelinquentTaxStatements', data);
        };

        $scope.searchAccounts = function () {
            substantialListService.resetReport($scope);
            substantialListService.searchPropertyAccounts($scope);
        };

        $scope.clearResults = function () {
            substantialListService.clearResults($scope);
        };

        $scope.isJurisdictionSelected = function() {
            return system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue.Key);
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('SubstantialListCtrl', substantialList)
        .controller('SubstantialListOwnerCtrl', substantialListOwner);
})();