(function () {
    var listForms = function ($scope, listService, fileUploadService) {
        $scope.title = 'Forms Bank';
        $scope.showInactive = false;

        $scope.searchFilter = function (formBank) {
            return listService.searchItem($scope, formBank);
        };

        listService.getItems($scope, '/Forms/List', $scope.title);

        $scope.downloadFile = function(item) {
            fileUploadService.downloadEntityFile($scope, item, item.EntityType, item.Id,'/Forms/DownloadFileKey', '/Forms/DownloadFile');
        };

        $scope.updateFormsBank = function(showInactive) {
            $scope.showInactive = showInactive;
            if (showInactive) {
                listService.getItems($scope, '/Forms/ListInactive', $scope.title);
            } else {
                listService.getItems($scope, '/Forms/List', $scope.title);
            }
        };
    };

    var editForm = function ($scope, $routeParams, navigate, flash, deactivateService, fileUploadService, editService, queryService, saveService, deleteService) {
        var url = '/Forms/Edit/' + $routeParams.id;
        $scope.action = 'edit';

        editService.getItem($scope, url, 'Edit Form');

        $scope.saveForm = function () {
            saveService.updateItem($scope, '/Forms/Update', function () {
                if (!system.utilities.isUndefinedOrNull($scope.uploadFile)) {
                    fileUploadService.uploadFile($scope, '/Forms/SaveFile', '/Forms/UploadFile');
                } else {
                    navigate.reload();
                }
            });
        };

        $scope.downloadFile = function() {
            fileUploadService.downloadEntityFile($scope, $scope.item, $scope.item.EntityType, $scope.item.Id,'/Forms/DownloadFileKey', '/Forms/DownloadFile');
        };

        $scope.deleteForm = function () {
            deleteService.deleteItem($scope, '/Forms/Delete', '/formsBank/');
        };

        $scope.deleteFormFile = function () {
            var data = {
                Id: $scope.item.Id
            };
            queryService.post2($scope, '/Forms/DeleteFile', data, function (response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.reactivateForm = function () {
            deactivateService.reactivateItem($scope, '/Forms/Reactivate');
        };

        $scope.deactivateForm = function () {
            deactivateService.deactivateItem($scope, '/Forms/Deactivate');
        };
    };

    var newForm = function ($scope, editService, saveService) {
        editService.getItem($scope, '/Forms/New/', 'New Form');

        $scope.saveForm = function () {
            saveService.createItem($scope, '/Forms/Save', 'form');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('FormsBankCtrl', listForms)
        .controller('FormEditCtrl', editForm)
        .controller('FormNewCtrl', newForm);
})();