(function () {
    var editBankruptcyCase = function ($scope, $routeParams, editService, saveService, bankruptcySearchService) {
        var url = '/BankruptcyCase/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Bankruptcy Case');

        $scope.saveBankruptcyCase = function() {
            saveService.updateItem($scope, '/BankruptcyCase/Update');
        };

        $scope.updateCourtDistrictsForState = function() {
            bankruptcySearchService.updateCourtDistrictsForState($scope);
        };

        $scope.updateCourtDivisionsForStateAndDistrict = function() {
            bankruptcySearchService.updateCourtDivisionsForStateAndDistrict($scope);
        };
    };

    var showBankruptcyCase = function ($scope, $routeParams, navigate, ajax, flash, queryService, workingSetService, editService, deleteService, documentSelectionService) {
        $scope.suitSearchResults = [];
        $scope.reasonToRemoveSuit = "";

        var url = '/BankruptcyCase/Details/' + $routeParams.id;
        editService.getItem($scope, url, 'Bankruptcy Case');

        $scope.deleteBankruptcyCase = function () {
            deleteService.deleteItem($scope, '/BankruptcyCase/Delete', '/bankruptcySearch/');
        };

        $scope.searchSuits = function () {
            var data = {
                Id: $scope.item.Id,
                DebtorSearchTerms: $scope.item.DebtorSearchTerms
            };
            queryService.post($scope, '/BankruptcyCase/SearchSuitsForBankruptcyCase', data).then(function(response) {
                $scope.suitSearchResults = response.SearchResults;
                $scope.item.BankruptciesLastChecked = response.SuitsLastChecked;
                $scope.item.ShouldSearchSuits = false;
            });
        };

        $scope.selectDocuments = function () {
            documentSelectionService.selectDocuments($scope, [], 'bankruptcyDocuments/' + $routeParams.id);
        };

        $scope.addSuits = function () {
            var data = {
                Id: $scope.item.Id,
                CaseIds: []
            };
            $scope.suitSearchResults.PropertyAccounts.filter(function (item) {
                if (item.Selected) {
                    data.CaseIds.push(item.CaseId);
                }
            });
            queryService.post2($scope, '/BankruptcyCase/AddSuitsToBankruptcyCase', data, function(response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.updateCaseId = function (caseId) {
          $scope.selectedCaseId = caseId;
        };

        $scope.removeSuit = function () {
            var data = {
                Id: $scope.item.Id,
                CaseId: $scope.selectedCaseId
            };
            queryService.post2($scope, '/BankruptcyCase/RemoveSuitFromBankruptcyCase', data, function(response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.sendLastAction = function() {
            var data = {
                Id: $scope.item.Id
            };
            ajax.post('/BankruptcyCase/SendLastAction', data)
                .success(function (response) {
                    flash.onEvent(response);
                });
        };
    };

    var newBankruptcyCase = function ($scope, $routeParams, flash, editService, saveService, queryService, bankruptcySearchService) {
        var url = '/BankruptcyCase/New/' + $routeParams.suitType;
        editService.getItem($scope, url, 'New Bankruptcy');

        $scope.saveBankruptcyCase = function () {
            saveService.createItem($scope, '/BankruptcyCase/Save', 'bankruptcy case', function (response) {
                return '/bankruptcyCase/' + response.Id + '/edit';
            });
        };

        $scope.updateCourtDistrictsForState = function() {
            bankruptcySearchService.updateCourtDistrictsForState($scope);
        };

        $scope.updateCourtDivisionsForStateAndDistrict = function() {
            bankruptcySearchService.updateCourtDivisionsForStateAndDistrict($scope);
        };

        $scope.updateBankruptcyCase = function() {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.PacerSummary)) {
                editService.getItem($scope, url);
            } else {
                queryService.post($scope, '/BankruptcyCase/PopulateBankruptcyCase', $scope.item).then(function (response) {
                    if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                        flash.onError(response.Alert);
                    } else {
                        $scope.item = response;
                    }
                });
            }
        };
    };

    var updateBankruptcyTaxes = function ($scope, $routeParams, editService, saveService) {
        $scope.caseId = $routeParams.id;
        $scope.caseType = 'bankruptcy';
        $scope.caseTitle = 'Bankruptcy Case';
        $scope.selectAll = {
            all: false
        };

        var url = '/BankruptcyCase/ShowTaxes/' + $scope.caseId;
        editService.getItem($scope, url, 'Update Taxes');

        $scope.updateTaxes = function () {
            var data = {
                Id: $scope.caseId,
                ItemIds: []

            };
            angular.forEach($scope.item.Tracts, function(tract) {
                angular.forEach(tract.PropertyAccounts, function(propertyAccount) {
                    angular.forEach(propertyAccount.TaxRecords,
                        function(taxRecord) {
                            if (taxRecord.Selected) {
                                data.ItemIds.push(taxRecord.Id);
                            }
                        });
                });
            });
            saveService.updateItemWithDataAndReload($scope, '/BankruptcyCase/UpdateTaxes/', data);
        };

        $scope.checkAllTaxRecords = function (tracts) {
            angular.forEach(tracts, function(tract) {
                tract.all = $scope.selectAll.all;
                angular.forEach(tract.PropertyAccounts, function(propertyAccount) {
                    angular.forEach(propertyAccount.TaxRecords,
                        function(taxRecord) {
                            taxRecord.Selected = $scope.selectAll.all;
                        });
                });
                tract.SelectAll = $scope.selectAll.all;
            });
        };

        $scope.checkAllTractTaxRecords = function (tract) {
            angular.forEach(tract.PropertyAccounts, function(propertyAccount) {
                angular.forEach(propertyAccount.TaxRecords,
                    function(taxRecord) {
                        taxRecord.Selected = tract.all;
                    });
            });
            tract.SelectAll = tract.all;
        };
    };

    var uploadBankruptcyCaseFiles = function ($scope, $routeParams, navigate, editService, fileUploadService) {
        var url = '/BankruptcyCase/ShowUploadFiles/' + $routeParams.id;
        var addNew = false;
        $scope.entityType = 'bankruptcy';
        $scope.entityDisplayType = 'Bankruptcy';

        $scope.sort = {
            column: "LastUpdatedAt",
            descending: true
        };

        $scope.sortList = function (data, after) {
            data.Id = $routeParams.id;
            fileUploadService.sortFiles($scope, '/BankruptcyCase/SortUploadedFiles', data, after);
        };

        $scope.editUploadedFile = function (item) {
            item.Edit = true;
        };

        $scope.refresh = function() {
            navigate.reload();
        };

        $scope.saveUploadedFile = function (item) {
            item.Edit = true;
        };

        $scope.addNewFile = function () {
            $scope.addNew = true;
        };

        $scope.downloadFile = function(item) {
            fileUploadService.downloadFile($scope, item);
        };

        $scope.uploadNewFile = function () {
            fileUploadService.uploadNewFile($scope, '/FilesUpload/Save', '/FilesUpload/UploadFile');
        };

        $scope.updateUploadedFile = function (item) {
            fileUploadService.updateUploadedFile($scope, item);
        };

        $scope.cancelUploadedFile = function (item) {
            item.Edit = false;
        };

        $scope.deleteUploadedFiles = function () {
            fileUploadService.deleteUploadedFiles($scope);
        };

        editService.getItem($scope, url, 'UploadFile Files');
    };

    angular.module('iMPACT.Controllers')
        .controller('BankruptcyCaseCtrl', showBankruptcyCase)
        .controller('BankruptcyCaseEditCtrl', editBankruptcyCase)
        .controller('BankruptcyCaseNewCtrl', newBankruptcyCase)
        .controller('BankruptcyCaseUploadCtrl', uploadBankruptcyCaseFiles)
        .controller('BankruptcyCaseUpdateTaxesCtrl', updateBankruptcyTaxes);
})();