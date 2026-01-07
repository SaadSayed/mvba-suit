(function () {
    var listCoPlaintiffTypes = function ($scope, listService, deleteService) {
        $scope.searchFilter = function (coPlaintiffType) {
            return listService.searchItem($scope, coPlaintiffType);
        };

        listService.getItems($scope, '/CoPlaintiffTypes/List', 'Co-Plaintiff Type List');

        $scope.deleteCoPlaintiffTypes = function () {
            deleteService.deleteItems($scope, '/CoPlaintiffTypes/DeleteMultiple');
        };
    };
    var editCoPlaintiffType = function ($scope, $routeParams, editService, saveService, deleteService) {
        var url = '/CoPlaintiffTypes/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Co-Plaintiff Type');

        $scope.saveCoPlaintiffType = function () {
            saveService.updateItem($scope, '/CoPlaintiffTypes/Update');
        };

        $scope.deleteCoPlaintiffType = function () {
            deleteService.deleteItem($scope, '/CoPlaintiffTypes/Delete', '/coPlaintiffTypes/');
        };
    };
    var newCoPlaintiffType = function ($scope, editService, saveService) {
        editService.getItem($scope, '/CoPlaintiffTypes/New/', 'New Co-Plaintiff Type');

        $scope.saveCoPlaintiffType = function () {
            saveService.createItem($scope, '/CoPlaintiffTypes/Save', 'coPlaintiffType');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('CoPlaintiffTypesCtrl', listCoPlaintiffTypes)
        .controller('CoPlaintiffTypeEditCtrl', editCoPlaintiffType)
        .controller('CoPlaintiffTypeNewCtrl', newCoPlaintiffType);
})();