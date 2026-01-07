(function () {
    var listEntities = function ($scope, listService) {
        $scope.searchFilter = function (entity) {
            return listService.searchItem($scope, entity);
        };

        $scope.listEntities = function () {
            listService.getItems($scope, '/Entities/List', 'Entity List');
        };

        $scope.listEntities();
    };
    var editEntity = function ($scope, $routeParams, editService, saveService) {
        var url = '/Entities/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Entity');

        $scope.saveEntity = function () {
            saveService.updateItem($scope, '/Entities/Update');
        };
    };
    var newEntity = function ($scope, $routeParams, editService, saveService) {
        editService.getItem($scope, '/Entities/New/', 'New Entity', function (item) {
            if ($routeParams.jurisdiction_key !== null) {
                for (var i = 0; i < item.Jurisdiction.Values.length; i++) {
                    if (item.Jurisdiction.Values[i].Key === $routeParams.jurisdiction_key) {
                        item.Jurisdiction.SelectedValue = item.Jurisdiction.Values[i];
                        break;
                    }
                }
            }
        });

        $scope.saveEntity = function () {
            saveService.createItem($scope, '/Entities/Save', 'entity');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('EntitiesCtrl', listEntities)
        .controller('EntityEditCtrl', editEntity)
        .controller('EntityNewCtrl', newEntity)
        ;
})();