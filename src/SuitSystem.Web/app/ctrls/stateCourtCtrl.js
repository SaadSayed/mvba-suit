(function () {
    var listStateCourts = function ($scope, listService, postService, deleteService) {
        $scope.searchFilter = function (stateCourt) {
            return listService.searchItem($scope, stateCourt);
        };

        listService.getItems($scope, '/StateCourts/List', 'State Court List');

        $scope.deleteStateCourts = function () {
            deleteService.deleteItems($scope, '/StateCourts/DeleteMultiple');
        };
    };

    var editStateCourt = function ($scope, $routeParams, editService, saveService, deleteService) {
        var url = '/StateCourts/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit State Court');

        $scope.saveStateCourt = function () {
            saveService.updateItem($scope, '/StateCourts/Update', function () {
                $scope.item.SelectedCounties = underscore.reject($scope.item.SelectedCounties, function (item) {
                    return !item.Selected;
                });
            });
        };

        $scope.deleteStateCourt = function () {
            deleteService.deleteItem($scope, '/StateCourts/Delete', '/stateCourts/');
        };

        $scope.refreshCodes = function () {
            saveService.updateItem($scope, '/StateCourts/RefreshCodesForStateCourt');
        };
    };

    var newStateCourt = function ($scope, editService, saveService) {
        editService.getItem($scope, '/StateCourts/New/', 'New State Court');

        $scope.saveStateCourt = function () {
            saveService.createItem($scope, '/StateCourts/Save', 'stateCourt');
        };
    };

    var configureCourt = function ($scope, $routeParams, editService) {
        $scope.editEFileConfig = false;
        $scope.editEFileConfigPartyType = false;
        $scope.editEFileConfigFilingType = false;

        $scope.pageUrl = '/StateCourts/Configure/' + $routeParams.countyId + '/' + $routeParams.id;
        editService.getItem($scope, $scope.pageUrl, 'eFiling Court Configuration');
    };

    angular.module('iMPACT.Controllers')
        .controller('StateCourtsCtrl', listStateCourts)
        .controller('StateCourtEditCtrl', editStateCourt)
        .controller('StateCourtNewCtrl', newStateCourt)
        .controller('StateCourtConfigureCtrl', configureCourt);
})();