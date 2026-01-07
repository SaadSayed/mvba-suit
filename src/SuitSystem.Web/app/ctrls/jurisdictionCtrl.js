(function () {
    var listJurisdictions = function ($scope, listService) {
        $scope.searchFilter = function (jurisdiction) {
            return listService.searchItem($scope, jurisdiction);
        };

        $scope.sort = {
            column: "JurisdictionCode",
            descending: false
        };

        $scope.updateJurisdictionList = function() {
            if ($scope.includeInactive) {
                listService.getItems($scope, '/Jurisdictions/ListAll', 'Jurisdiction List');
            } else {
                listService.getItems($scope, '/Jurisdictions/List', 'Jurisdiction List');
            }
        };
        listService.getItems($scope, '/Jurisdictions/List', 'Jurisdiction List');
    };

    var editJurisdiction = function ($scope, $routeParams, editService, saveService) {
        $scope.isSubjurisdictionCollapsed = false;
        $scope.isSystemCollapsed = false;
        $scope.isContractCollapsed = false;
        $scope.isDataloadCollapsed = false;

        $scope.edit_system_data = false;
        $scope.editSystemForm = function () {
            $scope.edit_system_data = true;
        };

        $scope.closeSystemForm = function () {
            $scope.edit_system_data = false;
        };
        
        $scope.edit_contract_data = false;
        $scope.editContractForm = function () {
            $scope.edit_contract_data = true;
        };

        $scope.closeContractForm = function () {
            $scope.edit_contract_data = false;
        };
        
        $scope.edit_dataload_data = false;
        $scope.editDataloadForm = function () {
            $scope.edit_dataload_data = true;
        };

        $scope.closeDataloadForm = function () {
            $scope.edit_dataload_data = false;
        };

        var url = '/Jurisdictions/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Jurisdiction', function() {
            $scope.itemId = $scope.item.Id;
            $scope.itemKeys = system.sortable.getItemKeys($scope.item.SelectedBucketPriorities);
        });

        $scope.saveJurisdiction = function () {
            saveService.updateItemAndReload($scope, '/Jurisdictions/Update');
        };

        $scope.sortUrl = "/Jurisdictions/UpdateBTotalsPriorities";
    };

    var newJurisdiction = function ($scope, editService, saveService) {
        $scope.is_new = true;
        $scope.edit_system_data = true;
        $scope.edit_contract_data = true;
        $scope.edit_dataload_data = true;

        editService.getItem($scope, '/Jurisdictions/New/', 'New Jurisdiction');

        $scope.saveJurisdiction = function () {
            saveService.createItem($scope, '/Jurisdictions/Save', 'jurisdiction');
        };
    };

    var uploadJurisdictionFiles = function ($scope, $routeParams, navigate, editService, fileUploadService) {
        var url = '/Jurisdictions/ListFiles/' + $routeParams.id;
        $scope.entityType = 'jurisdiction';
        $scope.entityDisplayType = 'Jurisdiction';
        $scope.addNew = false;

        $scope.sort = {
            column: "LastUpdatedAt",
            descending: true
        };

        $scope.addNewFile = function () {
            $scope.addNew = true;
        };

        $scope.uploadNewFile = function () {
            fileUploadService.uploadNewFile($scope, '/Jurisdictions/PrepareJurisdictionFileToUpload', '/Jurisdictions/UploadJurisdictionFile');
        };

        $scope.refresh = function() {
            navigate.reload();
        };

        $scope.updateUploadedFile = function (item) {
            fileUploadService.updateUploadedFile($scope, item);
        };

        $scope.editUploadedFile = function (item) {
            item.Edit = true;
        };

        $scope.cancelUploadedFile = function (item) {
            item.Edit = false;
        };

        $scope.deleteUploadedFiles = function () {
            var data = {
                Key: $scope.item.EntityKey
            };
            fileUploadService.deleteEntityFiles($scope, data, '/Jurisdictions/DeleteFiles');
        };

        $scope.downloadFile = function(item) {
            fileUploadService.downloadEntityFile($scope, item, item.EntityType, item.EntityId,'/Jurisdictions/PrepareJurisdictionFileToDownload', '/Jurisdictions/DownloadJurisdictionFile');
        };

        $scope.updateUploadedFile = function (item) {
            fileUploadService.updateEntityFile($scope, item, '/Jurisdictions/UpdateFile');
        };

        editService.getItem($scope, url, 'UploadFile Jurisdiction Files');
    };

    angular.module('iMPACT.Controllers')
        .controller('JurisdictionsCtrl', listJurisdictions)
        .controller('JurisdictionEditCtrl', editJurisdiction)
        .controller('JurisdictionFileUploadCtrl', uploadJurisdictionFiles)
        .controller('JurisdictionNewCtrl', newJurisdiction)
        ;
})();