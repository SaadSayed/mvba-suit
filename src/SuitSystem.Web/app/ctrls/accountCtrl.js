(function () {
    var accounts = function ($scope, queryService, mapper, substantialListService, printService, title, flash, $window) {
        $scope.controls = {};
 
        queryService.post($scope, '/Accounts/Index', null).then(function (response) {
            title.set('Search Accounts');
            $scope.item = response;
        });

        $scope.list = [];
        $scope.pageUrl = "/Accounts/SearchAccountsWithTextToCreateCase/";

        $scope.searchAccounts = function () {
            $scope.item.ReturnResultsMessage = '';
            $scope.list = [];

            var data = {
                JurisdictionKey: undefined,
                SearchAccountNumber: $scope.item.SearchAccountNumber,
                SearchGeoNumber: $scope.item.SearchGeoNumber,
                SearchName: $scope.item.SearchName,
                IncludeZeroDue: $scope.item.IncludeZeroDue,
                PageSize: $scope.item.PageSize,
                PageNumber: $scope.item.PageNumber,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue)) {
                data.JurisdictionKey = $scope.item.Jurisdiction.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.TaxCalculationMonth.SelectedValue)) {
                data.TaxCalculationMonth = $scope.item.TaxCalculationMonth.SelectedValue.Key;
            }

            $scope.$broadcast("search", data,  // see $scope.$on("search" in page.js
                function (response) {
                    $scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
                    $("#selectAll").prop("checked", false); // otherwise page redraws with only select-all checked
            });
        };

        $scope.showBatchInfo = function () {
            substantialListService.showBatchInfo($scope);
        };

        $scope.addAccountsToBatch = function (batch) {
            substantialListService.addAccountsToBatch($scope, batch);
        };

        $scope.haveAccountNumber = function() {
            return system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SearchAccountNumber);
        };

        $scope.haveGeoNumber = function() {
            return system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SearchGeoNumber);
        };

        $scope.haveName = function() {
            return system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.SearchName);
        };

        $scope.isJurisdictionSelected = function () {
            return system.utilities.isNotUndefinedOrNullOrEmpty($scope.item) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction) && 
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue) &&
                system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Jurisdiction.SelectedValue.Key);
        };

        $scope.resetProcessing = function () {
            substantialListService.cancelDownload($scope);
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
                } else {
                    value.Selected = false;
                }
            });
        };

        $scope.downloadAccountList = function () {
            $scope.item.EnterprisePropertyAccountIds = []; // ignore checked items
            var data = mapper.formatServerSentData($scope.item);
            printService.downloadDocument($scope, '/Accounts/GenerateAccountList', '/Accounts/DownloadAccountList', data, function () {
                system.utilities.closeModal("setPropertyAccountCount");
            });
        };

        $scope.anyAccountsChecked = function() {
            var data = $scope.getCheckedAccounts();
            return data.EnterprisePropertyAccountIds.length > 0;
        };

        $scope.getCheckedAccounts = function() {
            var data = {
                EnterprisePropertyAccountIds: []
            };
            angular.forEach($scope.list,
                function(account) {
                    if (account.Selected) {
                        data.EnterprisePropertyAccountIds.push(account.EnterprisePropertyAccountId);
                    }
                });
            return data;
        };

        $scope.downloadSelectedAccountList = function () {
            var data = $scope.getCheckedAccounts();
            $scope.item.EnterprisePropertyAccountIds = data.EnterprisePropertyAccountIds;
            printService.downloadDocument($scope, '/Accounts/GenerateAccountList', '/Accounts/DownloadAccountList', $scope.item);
        };

        $scope.showDownloadAllButton = function () {
            if ($scope.anyAccountsChecked()) {
                return false;
            }
            return $scope.isJurisdictionSelected() || $scope.haveAccountNumber() || $scope.haveGeoNumber() || $scope.haveName();
        };

        $scope.showDownloadCheckedButton = function() {
            if (!$scope.anyAccountsChecked()) {
                return false;
            }
            return $scope.isJurisdictionSelected() ||
                $scope.haveAccountNumber() ||
                $scope.haveGeoNumber() ||
                $scope.haveName();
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

        $scope.downloadAccountExport = function () {
            $scope.item.EnterprisePropertyAccountIds = []; // ignore checked items
            printService.downloadDocument($scope,
                '/Accounts/GenerateAccountExport',
                '/Accounts/DownloadAccountExport',
                $scope.item);
        };

        $scope.downloadSelectedAccountExport = function() {
            var data = $scope.getCheckedAccounts();
            $scope.item.EnterprisePropertyAccountIds = data.EnterprisePropertyAccountIds;
            printService.downloadDocument($scope,
                '/Accounts/GenerateAccountExport',
                '/Accounts/DownloadAccountExport',
                $scope.item);
        };

        $scope.downloadMapout = function () {
            var data = $scope.getCheckedAccounts();
            $scope.item.EnterprisePropertyAccountIds = data.EnterprisePropertyAccountIds;
            printService.downloadDocument($scope,
                '/Accounts/GenerateTaxRecordsInMapoutFormat',
                '/SubstantialList/DownloadTaxRecordsInMapoutFormat',
                $scope.item);
        };

        $scope.downloadDelinquentTaxStatement = function () {

            var data = $scope.getCheckedAccounts();
            $scope.item.EnterprisePropertyAccountIds = data.EnterprisePropertyAccountIds;

            printService.printItem($scope, '/Batches/GenerateDelinquentTaxStatements', '/Batches/DownloadDelinquentTaxStatements', $scope.item);
        };
    };

    var accountDetails = function ($scope, $routeParams, title, dataLoadService) {
        $scope.account = null;
        $scope.edit = false;
        title.set('Tax Roll Account Details');

        var data = {
            EnterprisePropertyAccountId: $routeParams.id
        };
        dataLoadService.load($scope, data);
    };

    var importAccounts = function ($scope, $http, queryService, editService, saveService, flash, printService, mapper) {
        $scope.showUploadFile = false;
        $scope.showInputScreen = false;
        $scope.showBatchName = false;
        $scope.list = [];

        editService.getItem($scope, '/ImportAccounts/New', 'Import Accounts', function () {
        });

        $scope.displayUploadFile = function() {
            $scope.showUploadFile = true;
            $scope.showInputScreen = false;
        };

        $scope.displayInputScreen = function() {
            $scope.showInputScreen = true;
            $scope.showUploadFile = false;
        };

        $scope.importFromFile = function() {
            var self = this;
            if (system.utilities.isUndefinedOrNull($scope.uploadFile)) {
                flash.onEvent(system.utilities.getErrorAlert('Please select a file before continuing'));
                return;
            }

            if (!$scope.uploadFile.type.includes('ms-excel')) {
                flash.onEvent(system.utilities.getErrorAlert('Only csv files are allowed'));
                return;
            }

            saveService.updateItemWithData($scope, '/ImportAccounts/ImportAccountsFromFile', $scope.item, function (response) {
                var form = new FormData();
                form.append('file', $scope.uploadFile);
                form.append('key', response.Key);

                $http.post('/ImportAccounts/UploadFile',
                    form,
                    {
                        withCredentials: true,
                        headers: { 'Content-Type': undefined },
                        transformRequest: angular.identity
                    }).then(function(response) {
                        flash.onEvent(response.data);
                });
            });
        };

        $scope.verifyAccounts = function () {
            if ($scope.showUploadFile) {
                $scope.importFromFile();
            } else if($scope.showInputScreen) {
                queryService.post($scope, '/ImportAccounts/ListMatchingAccounts', $scope.item).then(function (response) {
                    flash.onEvent(response.Alert);
                    if (flash.isSuccess(response.Alert)) {
                        $scope.item = response;
                        $scope.list = response.AccountInfo;
                    }
                });
            }
        };

        $scope.getSelectedAccounts = function() {
            var selectedAccounts = [];
            angular.forEach($scope.item.AccountInfo,
                function(account) {
                    if (account.Selected) {
                        selectedAccounts.push(account.Key);
                    }
                });
            return selectedAccounts;
        };

        $scope.anyAccountsChecked = function() {
            return $scope.getSelectedAccounts().length > 0;
        };

        $scope.reloadPage = function () {
            editService.getItem($scope, '/ImportAccounts/New', 'Import Accounts', function () {
            });
        };
        
        $scope.updateAction = function (action) {
            angular.forEach($scope.item.Action, function (value) {
                if (value.Key === action.Key) {
                    value.Selected = true;
                    $scope.item.SelectedAction = value.Key;
                }
                else {
                    value.Selected = false;
                }
            });
        };

        // user clicked yes on are-you-sure
        $scope.updateHolds = function () {
            $scope.item.SelectedAccounts = $scope.getSelectedAccounts();
            $scope.item.AccountInfo = []; // don't need this data
            queryService.post($scope, '/ImportAccounts/UpdateHolds', $scope.item).then(function (response) {
                if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                    flash.onEvent(response.Alert);
                }
                $("#selectAll").prop("checked", false); // otherwise page redraws with only select-all checked
                $scope.verifyAccounts();
            });
        };

        $scope.downloadAccountExport = function () {
            var data = mapper.formatServerSentData($scope.item);
            printService.downloadDocument($scope, '/ImportAccounts/GenerateAccountExport', '/ImportAccounts/DownloadAccountExport', data);
        };

        $scope.downloadMapout = function () {
            var data = {
                Jurisdiction: $scope.item.Jurisdiction.SelectedValue,
                EnterprisePropertyAccountIds: []
            };
            $scope.list.filter(function (item) {
                if (item.Selected) {
                    data.EnterprisePropertyAccountIds.push(item.EnterprisePropertyAccountId);
                }
            });
            if (data.EnterprisePropertyAccountIds.length === 0) {
                $scope.list.filter(function(item) {
                    data.EnterprisePropertyAccountIds.push(item.EnterprisePropertyAccountId);
                });
            }
            printService.printItem($scope, '/SubstantialList/GenerateTaxRecordsInMapoutFormat', '/SubstantialList/DownloadTaxRecordsInMapoutFormat', data);
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('AccountsCtrl', accounts)
        .controller('AccountCtrl', accountDetails)
        .controller('ImportAccountsCtrl', importAccounts)
        ;
})();