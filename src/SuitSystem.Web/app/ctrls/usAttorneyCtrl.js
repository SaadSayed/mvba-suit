(function () {
    var listUSAttorneys = function ($scope, listService, deleteService, printService) {
        $scope.searchFilter = function (usAttorneys) {
            return listService.searchItem($scope, usAttorneys);
        };

        listService.getItems($scope, '/USAttorneys/List', 'U.S. Attorney List');

        $scope.deleteUSAttorneys = function () {
            deleteService.deleteItems($scope, '/USAttorneys/DeleteMultiple');
        };

        $scope.printUSAttorneys = function () {
            printService.printItems($scope, '/USAttorneys/PrintLabels', '/USAttorneys/Download');
        };
    };
    var editUSAttorney = function ($scope, $routeParams, editService, saveService, printService, deleteService) {
        var url = '/USAttorneys/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit U.S. Attorney');

        $scope.saveUSAttorney = function () {
            saveService.updateItem($scope, '/USAttorneys/Update');
        };

        $scope.deleteUSAttorney = function () {
            deleteService.deleteItem($scope, '/USAttorneys/Delete', '/usAttorneys/');
        };

        $scope.printUSAttorney = function () {
            printService.printItem($scope, '/USAttorneys/PrintLabel', '/USAttorneys/Download');
        };
    };
    var newUSAttorney = function ($scope, editService, saveService) {
        editService.getItem($scope, '/USAttorneys/New/', 'New U.S. Attorney');

        $scope.saveUSAttorney = function () {
            saveService.createItem($scope, '/USAttorneys/Save', 'usAttorney');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('USAttorneysCtrl', listUSAttorneys)
        .controller('USAttorneyEditCtrl', editUSAttorney)
        .controller('USAttorneyNewCtrl', newUSAttorney);
})();