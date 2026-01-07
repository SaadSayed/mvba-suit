(function () {
    var listLawOfficers = function ($scope, listService, deleteService, printService) {
        $scope.searchFilter = function (lawOfficer) {
            if ($scope.serviceOfficersOnly && !lawOfficer.IsServiceOfficer) {
                return false;
            }
            return listService.searchItem($scope, lawOfficer);
        };

        listService.getItems($scope, '/LawOfficers/List', 'Law Officer List');

        $scope.deleteLawOfficers = function () {
            deleteService.deleteItems($scope, '/LawOfficers/DeleteMultiple');
        };

        $scope.printLawOfficers = function () {
            printService.printItems($scope, '/LawOfficers/PrintLabels', '/LawOfficers/Download');
        };
    };
    var editLawOfficer = function ($scope, $routeParams, editService, saveService, printService, deleteService) {
        var url = '/LawOfficers/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Law Officer', function() {
            $scope.isEdit = true;
        });

        $scope.saveLawOfficer = function () {
            saveService.updateItem($scope, '/LawOfficers/Update');
        };

        $scope.deleteLawOfficer = function () {
            deleteService.deleteItem($scope, '/LawOfficers/Delete', '/lawOfficers/');
        };

        $scope.printLawOfficer = function () {
            printService.printItem($scope, '/LawOfficers/PrintLabel', '/LawOfficers/Download');
        };
    };
    var newLawOfficer = function ($scope, editService, saveService) {
        editService.getItem($scope, '/LawOfficers/New/', 'New Law Officer');

        $scope.saveLawOfficer = function () {
            saveService.createItem($scope, '/LawOfficers/Save', 'lawOfficer');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('LawOfficersCtrl', listLawOfficers)
        .controller('LawOfficerEditCtrl', editLawOfficer)
        .controller('LawOfficerNewCtrl', newLawOfficer);
})();