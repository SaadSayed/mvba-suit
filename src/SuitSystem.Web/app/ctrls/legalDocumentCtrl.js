(function () {
    var listLegalDocuments = function ($scope, listService) {
        $scope.searchFilter = function (legalDocument) {
            return listService.searchItem($scope, legalDocument);
        };

        listService.getItems($scope, '/LegalDocuments/List', 'Legal Document List', function () {
            $scope.itemIds = system.sortable.getItemIds($scope.items);
        });

        $scope.sortUrl = "/LegalDocuments/NormalizeDisplayOrderNumbers";
    };

    var editLegalDocument = function ($scope, $routeParams, editService, saveService, deleteService) {
        var url = '/LegalDocuments/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Legal Document');

        $scope.saveLegalDocument = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.DocumentType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.DocumentType.SelectedValue)) {
                data.DocumentTypeKey = $scope.item.DocumentType.SelectedValue.Key;
            }
        
            var selected = [];
            angular.forEach($scope.item.FilingTypes, function (filingType) {
                if (filingType.Selected) {
                    selected.push(filingType.Key);
                }
            });
            data.SelectedFilingTypeKeys = selected;

            // if the user successfully changes BaseTypeName then we end up with a new Id
            saveService.updateItemWithDataAndReload($scope, '/LegalDocuments/Update', data, 'legalDocument', function () {
                $scope.item.IsInitialFiling = false;
                $scope.item.IsSubsequentFiling = false;
                angular.forEach($scope.item.FilingTypes, function (filingType) {
                    if (filingType.Selected) {
                        if (filingType.Key === 'initial' || filingType.Key === 'both') {
                            $scope.item.IsInitialFiling = true;
                        }
                        if (filingType.Key === 'subsequent' || filingType.Key === 'both') {
                            $scope.item.IsSubsequentFiling = true;
                        }
                    }
                });
            });
        };

        $scope.deleteLegalDocument = function () {
            deleteService.deleteItem($scope, '/LegalDocuments/Delete', '/legalDocuments/');
        };

        $scope.updateFilingType = function (filingType) {
            angular.forEach($scope.item.FilingTypes, function (f) {
                f.Selected = false;
            });
            filingType.Selected = true;
        };

        $scope.updateName = function () {
            $scope.item.Name = $scope.item.DocumentType.SelectedValue.Key === 'none' ? '' : $scope.item.DocumentType.SelectedValue.Value;
        };
    };

    var newLegalDocument = function ($scope, editService, saveService) {
        $scope.title = 'New Legal Document';

        editService.getItem($scope, '/LegalDocuments/New/');

        $scope.saveLegalDocument = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.DocumentType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.DocumentType.SelectedValue)) {
                data.DocumentTypeKey = $scope.item.DocumentType.SelectedValue.Key;
            }

            var selected = [];
            angular.forEach($scope.item.FilingTypes, function (filingType) {
                if (filingType.Selected) {
                    selected.push(filingType.Key);
                }
            });
            data.SelectedFilingTypeKeys = selected;

            saveService.createItemWithData($scope, '/LegalDocuments/Save', data, 'legalDocument');
        };


        $scope.updateFilingType = function (filingType) {
            angular.forEach($scope.item.FilingTypes, function (f) {
                f.Selected = false;
            });
            filingType.Selected = true;
        };

        $scope.updateName = function () {
            $scope.item.Name = $scope.item.DocumentType.SelectedValue.Key === 'none' ? '' : $scope.item.DocumentType.SelectedValue.Value;
        };
    };

    var configureLegalDocument = function ($scope, $routeParams, editService, saveService) {
        $scope.editSuitFilingType = false;
        $scope.pageUrl = '/LegalDocuments/ConfigureFilingCodes/' + $routeParams.id + '/' + $routeParams.filing;
        editService.getItem($scope, $scope.pageUrl, "Configure Legal Document Filing Codes");

        $scope.saveClerk = function () {
            saveService.updateItem($scope, '/LegalDocuments/Update');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('LegalDocumentsCtrl', listLegalDocuments)
        .controller('LegalDocumentEditCtrl', editLegalDocument)
        .controller('LegalDocumentNewCtrl', newLegalDocument)
        .controller('LegalDocumentConfigureCtrl', configureLegalDocument);
})();