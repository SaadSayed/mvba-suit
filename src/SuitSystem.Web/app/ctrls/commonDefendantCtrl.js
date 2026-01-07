(function () {
    var listCommonDefendants = function ($scope, listService, deleteService, printService, fileUploadService) {
        $scope.searchFilter = function (clerk) {
            return listService.searchItem($scope, clerk);
        };

        listService.getItems($scope, '/CommonDefendants/List', 'Common Defendant List');

        $scope.deleteCommonDefendants = function () {
            deleteService.deleteItems($scope, '/CommonDefendants/DeleteMultiple');
        };

        $scope.printCommonDefendants = function () {
            printService.printItems($scope, '/CommonDefendants/PrintLabels', '/CommonDefendants/Download');
        };

        $scope.downloadFile = function(item, id) {
            fileUploadService.downloadEntityFile($scope, item, item.EntityType, id,'/CommonDefendants/PrepareDefendantFileToDownload', '/CommonDefendants/DownloadDefendantFile');
        };
    };

    var editCommonDefendant = function ($scope, $routeParams, editService, saveService, printService, deleteService, defendantService, fileUploadService) {

        $scope.onCapacityChange = function() {
            defendantService.onCapacityChange($scope);
        };

        $scope.onDefendantTypeChange = function() {
            defendantService.onDefendantTypeChange($scope);
        };

        $scope.onServiceTypeChange = function() {
            defendantService.onServiceTypeChange($scope);
        };

        $scope.onCommonServicePartyChange = function() {
            defendantService.onCommonServicePartyChange($scope);
        };

        var url = '/CommonDefendants/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Common Defendant');

        $scope.saveCommonDefendant = function () {
            saveService.updateItem($scope, '/CommonDefendants/Update');
        };

        $scope.deleteCommonDefendant = function () {
            deleteService.deleteItem($scope, '/CommonDefendants/Delete', '/commonDefendants/');
        };

        $scope.printCommonDefendant = function () {
            printService.printItem($scope, '/CommonDefendants/PrintLabel', '/CommonDefendants/Download');
        };
    };

    var newCommonDefendant = function ($scope, editService, saveService, defendantService) {
        $scope.onCapacityChange = function() {
            defendantService.onCapacityChange($scope);
        };

        $scope.onDefendantTypeChange = function() {
            defendantService.onDefendantTypeChange($scope);
        };

        $scope.onServiceTypeChange = function() {
            defendantService.onServiceTypeChange($scope);
        };

        $scope.onCommonServicePartyChange = function() {
            defendantService.onCommonServicePartyChange($scope);
        };

        editService.getItem($scope, '/CommonDefendants/New/', 'New Common Defendant');

        $scope.saveCommonDefendant = function () {
            saveService.createItem($scope, '/CommonDefendants/Save', 'commonDefendant');
        };
    };

    var uploadCommonDefendantFiles = function ($scope, $routeParams, navigate, editService, fileUploadService) {
        var url = '/CommonDefendants/ListFiles/' + $routeParams.id;
        $scope.entityType = 'commonDefendant';
        $scope.entityDisplayType = 'Common Defendant';
        $scope.addNew = false;

        $scope.sort = {
            column: "LastUpdatedAt",
            descending: true
        };

        $scope.addNewFile = function () {
            $scope.addNew = true;
        };

        $scope.uploadNewFile = function () {
            fileUploadService.uploadNewFile($scope, '/CommonDefendants/PrepareDefendantFileToUpload', '/CommonDefendants/UploadDefendantFile');
        };

        $scope.updateUploadedFile = function (item) {
            fileUploadService.updateUploadedFile($scope, item);
        };

        $scope.editUploadedFile = function (item) {
            item.Edit = true;
        };

        $scope.refresh = function() {
            navigate.reload();
        };

        $scope.cancelUploadedFile = function (item) {
            item.Edit = false;
        };

        $scope.deleteUploadedFiles = function () {
            var data = {
                Id: $scope.item.EntityId
            };
            fileUploadService.deleteEntityFiles($scope, data, '/CommonDefendants/DeleteFiles');
        };

        $scope.downloadFile = function(item) {
            fileUploadService.downloadEntityFile($scope, item, item.EntityType, item.EntityId,'/CommonDefendants/PrepareDefendantFileToDownload', '/CommonDefendants/DownloadDefendantFile');
        };

        $scope.updateUploadedFile = function (item) {
            fileUploadService.updateEntityFile($scope, item, '/CommonDefendants/UpdateFile');
        };

        editService.getItem($scope, url, 'UploadFile Common Defendant Files');
    };

    angular.module('iMPACT.Controllers')
        .controller('CommonDefendantsCtrl', listCommonDefendants)
        .controller('CommonDefendantEditCtrl', editCommonDefendant)
        .controller('CommonDefendantFileUploadCtrl', uploadCommonDefendantFiles)
        .controller('CommonDefendantNewCtrl', newCommonDefendant);
})();