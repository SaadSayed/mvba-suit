(function () {
    var editSuitCoPlaintiff = function ($scope, $routeParams, editService, saveService, deleteService) {
        $scope.caseId = $routeParams.caseId;

        var url = '/SuitCoPlaintiffs/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Co-Plaintiff');

        $scope.saveCoPlaintiff = function () {
            saveService.updateItem($scope, '/SuitCoPlaintiffs/Update');
        };

        $scope.deleteCoPlaintiff = function () {
            deleteService.deleteItem($scope, '/SuitCoPlaintiffs/Delete', '/suitCase/' + $scope.caseId);
        };
    };

    var newSuitCoPlaintiff = function ($scope, $routeParams, editService, saveService) {
        $scope.caseId = $routeParams.caseId;

        var url = '/SuitCoPlaintiffs/New/' + $scope.caseId;

        editService.getItem($scope, url, 'New Co-Plaintiff');

        $scope.saveCoPlaintiff = function () {
            saveService.createItem($scope, '/SuitCoPlaintiffs/Save', 'suitCoPlaintiff', function (response) {
                return '/suitCoPlaintiff/' + $scope.caseId + '/' + response.Id + '/edit';
            });
        };
    };

    var sortSuitCoPlaintiffs = function ($scope, $routeParams, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.partyType = "CoPlaintiff";
        title.set('Order CoPlaintiffs');
        $scope.searchFilter = function (defendant) {
            return listService.searchItem($scope, defendant);
        };

        queryService.get($scope, '/SuitCoPlaintiffs/List/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.itemId = $scope.caseId;
            $scope.itemKeys = system.sortable.getItemIds(response.Items);
        });

        $scope.sortUrl = "/SuitCoPlaintiffs/Sort";
    };

    angular.module('iMPACT.Controllers')
        .controller('SuitCoPlaintiffEditCtrl', editSuitCoPlaintiff)
        .controller('SuitCoPlaintiffNewCtrl', newSuitCoPlaintiff)
        .controller('SuitCoPlaintiffsSortCtrl', sortSuitCoPlaintiffs);
})();