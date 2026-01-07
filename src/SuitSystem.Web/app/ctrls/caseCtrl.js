(function () {
    var editCase = function ($scope, $routeParams, flash, navigate, editService, saveService, workingSetService) {
        var url = '/Case/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Case');

        $scope.save = function () {
            saveService.updateItem($scope, '/Case/Update', function (response) {
                flash.onRedirect(response);
                navigate.toUrl("suitCase/" + $scope.item.Id);
            });
        };

        $scope.saveCase = function () {
            var currentDate = new Date();
            if (new Date($scope.item.FileDate) > currentDate || new Date($scope.item.JudgmentDate) > currentDate) {
                system.utilities.showModal("modalFutureDates");
            } else {
                $scope.save();
            }
        };

        $scope.confirmSave = function () {
            system.utilities.closeModal("modalFutureDates");
            $scope.save();
        };

        $scope.getFutureDateMessage = function () {
            var currentDate = new Date();

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item)) {
                if (new Date($scope.item.FileDate) > currentDate && new Date($scope.item.JudgmentDate) > currentDate) {
                    return "File Date and Judgment Date are set to dates in the future";
                } else if (new Date($scope.item.FileDate) > currentDate) {
                    return "File Date is set to a date in the future";
                } else if (new Date($scope.item.JudgmentDate) > currentDate) {
                    return "Judgment Date is set to a date in the future";
                }
            }
        };

        $scope.updateCourtsForCounty = function () {
            workingSetService.updateCourtsForCounty($scope, $scope.item.County.SelectedValue.Id, $scope.item.CourtType.SelectedValue, function (response) {
                $scope.item.CourtNumber = response;
            });
        };

        $scope.showConfirmDeletion = function () {
            if ($scope.item.ShouldBeDeleted) {
                system.utilities.showModal("modalConfirmDeletion");
            }
        };

        $scope.confirmDeletion = function (value) {
            $scope.item.ShouldBeDeleted = value;
            system.utilities.closeModal("modalConfirmDeletion");
        };

        $scope.updateSuitType = function (suitType) {
            $scope.item.SelectedSuitType = suitType.Value;
        };
    };

    var showCase = function ($scope, $routeParams, $rootScope, ajax, title, navigate, flash, documentSelectionService, deactivateService, queryService, workingSetService, editService) {
        $scope.bankruptcySearchResults = [];
        $scope.reasonToRemoveBankruptcy = "";
        $scope.selectedBankruptcyCaseId = "";

        var url = '/Case/Details/' + $routeParams.id;

        editService.getItem($scope, url, 'Case', function (response) {
            title.set(response.CaseTitle);
        });

        $scope.selectDocuments = function (optionalId) {
            var id = optionalId;
            if (id === undefined) {
                id = $routeParams.id;
            }
            documentSelectionService.selectDocuments($scope, [], 'caseDocuments/' + id);
        };

        $scope.deleteCase = function () {
            queryService.post2($scope, '/Case/Delete', $scope.item.DeleteCase, function (response) {
                flash.onRedirect(response);
                navigate.to('/caseSearch/');
            });
        };

        $scope.deactivateCase = function () {
            queryService.post2($scope, '/Case/Deactivate', $scope.item.DeactivateCase, function (response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.calculateTaxes = function () {
            var data = {
                Id: $scope.item.Id,
                TaxCalculationMonth: $scope.item.TaxCalculationMonth.SelectedValue.Key,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };
            queryService.post($scope, '/Case/CalculateTaxes', data).then(function (response) {
                $scope.item.TotalTaxDue = response.TotalTax;
            });
        };

        $scope.searchBankruptcies = function () {
            var data = {
                Id: $scope.item.Id,
                DefendantSearchTerms: $scope.item.DefendantSearchTerms
            };
            queryService.post($scope, '/Case/SearchBankruptciesForCase', data).then(function (response) {
                $scope.bankruptcySearchResults = response.SearchResults;
                $scope.item.BankruptciesLastChecked = response.BankruptciesLastChecked;
                $scope.item.ShouldSearchBankruptcies = false;
            });
        };

        $scope.addCasesToWorkingSet = function (workingSet) {
            var data = {
                WorkingSetId: workingSet.Id,
                CaseIds: [$scope.item.Id]
            };
            workingSetService.addToWorkingSet($scope, data, true);
        };

        $scope.removeCaseFromWorkingSet = function (workingSet) {
            var data = {
                Id: workingSet.Id,
                ItemIds: [$scope.item.Id]
            };

            queryService.post2($scope, '/WorkingSets/RemoveCases', data, function (response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.$watch('WorkingSet', function () {
            if (!system.utilities.isUndefinedOrNull($rootScope.WorkingSet)) {
                if ($scope.workingSetCount === undefined) {
                    $scope.workingSetCount = $rootScope.WorkingSet.Count;
                }
                if ($scope.workingSetCount !== $rootScope.WorkingSet.Count) {
                    navigate.reload();
                }
            }
        });

        $scope.updateBankruptcyCaseId = function (bankruptcyCaseId) {
            $scope.selectedBankruptcyCaseId = bankruptcyCaseId;
        };

        $scope.reactivateCase = function () {
            deactivateService.reactivateItem($scope, '/Case/Reactivate');
        };

        $scope.sendLastAction = function() {
            var data = {
                Id: $scope.item.Id
            };
            ajax.post('/Case/SendLastAction', data)
                .success(function (response) {
                    flash.onEvent(response);
                });
        };

        $scope.updateParties = function() {
            var data = {
                Id: $scope.item.Id
            };
            ajax.post('/Case/UpdateParties', data)
                .success(function (response) {
                    flash.onRedirect(response);
                    navigate.reload();
                });
        };

        $scope.addBankruptcies = function () {
            var data = {
                Id: $scope.item.Id,
                BankruptcyCaseIds: []
            };
            $scope.bankruptcySearchResults.PropertyAccounts.filter(function (item) {
                if (item.Selected) {
                    data.BankruptcyCaseIds.push(item.BankruptcyCaseId);
                }
            });
            queryService.post2($scope, '/Case/AddBankruptciesToCase', data, function (response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.removeBankruptcy = function () {
            var data = {
                Id: $scope.item.Id,
                BankruptcyCaseId: $scope.selectedBankruptcyCaseId
            };
            queryService.post2($scope, '/Case/RemoveBankruptcyFromCase', data, function (response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.generateLisPendens = function() {
            var selectedItems = [];
            selectedItems.push($scope.item.Id);
            documentSelectionService.selectReleaseOfLisPendens($scope, selectedItems, $routeParams.id, 'generateLisPendensForCase/'+ $scope.item.Id);
        };
    };

    var newCase = function ($scope, $routeParams, editService, saveService, workingSetService) {
        var url = '/Case/New/' + $routeParams.suitType;
        editService.getItem($scope, url, 'New Case');

        $scope.saveCase = function () {
            saveService.createItem($scope, '/Case/Save', 'case');
        };

        $scope.updateCourtsForCounty = function () {
            workingSetService.updateCourtsForCounty($scope, $scope.item.County.SelectedValue.Id, $scope.item.CourtType.SelectedValue, function (response) {
                $scope.item.CourtNumber = response;
            });
        };
    };

    var updateSuitTaxes = function ($scope, $routeParams, editService, updateTaxService) {
        $scope.caseId = $routeParams.id;
        $scope.caseType = 'suitCase';
        $scope.caseTitle = 'Case';

        var url = '/Case/ShowTaxes/' + $scope.caseId;
        editService.getItem($scope, url, 'Update Taxes');

        $scope.updateTaxes = function() {
            updateTaxService.updateCaseTaxes($scope, $scope.caseId, $scope.item.Tracts);
        };
    };

    var uploadCaseFiles = function ($scope, $routeParams, navigate, editService, fileUploadService) {
        var url = '/Case/ShowUploadFiles/' + $routeParams.id;
        var addNew = false;
        $scope.entityType = 'suitCase';
        $scope.entityDisplayType = 'Case';

        $scope.sort = {
            column: "LastUpdatedAt",
            descending: true
        };

        $scope.sortList = function (data, after) {
            data.Id = $scope.item.Id;
            fileUploadService.sortFiles($scope, '/Case/SortUploadedFiles', data, after);
        };

        $scope.refresh = function() {
            navigate.reload();
        };

        $scope.editUploadedFile = function (item) {
            item.Edit = true;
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
        .controller('CaseCtrl', showCase)
        .controller('CaseEditCtrl', editCase)
        .controller('CaseNewCtrl', newCase)
        .controller('CaseUploadCtrl', uploadCaseFiles)
        .controller('CaseUpdateTaxesCtrl', updateSuitTaxes);
})();