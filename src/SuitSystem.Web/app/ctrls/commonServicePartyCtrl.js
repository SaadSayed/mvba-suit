(function () {
    var listCommonServiceParties = function ($scope, listService, deleteService, printService) {
        $scope.searchFilter = function (commonServiceParty) {
            return listService.searchItem($scope, commonServiceParty);
        };

        listService.getItems($scope, '/CommonServiceParties/List', 'Common Service Party List');

        $scope.deleteCommonServiceParties = function () {
            deleteService.deleteItems($scope, '/CommonServiceParties/DeleteMultiple');
        };

        $scope.printCommonServiceParties = function () {
            printService.printItems($scope, '/CommonServiceParties/PrintLabels', '/CommonServiceParties/Download');
        };
    };
    var editCommonServiceParty = function ($scope, $routeParams, editService, saveService, printService, deleteService) {
        var url = '/CommonServiceParties/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Common Service Party');

        $scope.saveCommonServiceParty = function () {
            saveService.updateItem($scope, '/CommonServiceParties/Update');
        };

        $scope.deleteCommonServiceParty = function () {
            deleteService.deleteItem($scope, '/CommonServiceParties/Delete', '/commonServiceParties/');
        };

        $scope.printCommonServiceParty = function () {
            printService.printItem($scope, '/CommonServiceParties/PrintLabel', '/CommonServiceParties/Download');
        };
    };
    var newCommonServiceParty = function ($scope, editService, saveService) {
        editService.getItem($scope, '/CommonServiceParties/New/', 'New Common Service Party');

        $scope.saveCommonServiceParty = function () {
            saveService.createItem($scope, '/CommonServiceParties/Save', 'commonServiceParty');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('CommonServicePartiesCtrl', listCommonServiceParties)
        .controller('CommonServicePartyEditCtrl', editCommonServiceParty)
        .controller('CommonServicePartyNewCtrl', newCommonServiceParty);
})();