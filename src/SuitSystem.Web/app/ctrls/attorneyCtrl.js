(function () {
    var listAttorneys = function ($scope, listService) {
        $scope.searchFilter = function (attorney) {
            return listService.searchItem($scope, attorney, 'Attorney List');
        };

        listService.getItems($scope, '/Attorneys/List', 'Attorney List' );
    };
    var editAttorney = function ($scope, $routeParams, editService, saveService) {
        var url = '/Attorneys/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Attorney');

        $scope.saveAttorney = function () {
            var data = saveService.mapItem($scope.item);
            data.GenderKey = $scope.item.Gender;

            if (system.utilities.isNotUndefinedOrNullOrEmpty(data.EFileTexasGuid) && system.utilities.isNotUndefinedOrNullOrEmpty(data.EFileTexasGuid.SelectedValue)) {
                data.EFileTexasGuidKey = data.EFileTexasGuid.SelectedValue.Key;
            }

            saveService.updateItemWithData($scope, '/Attorneys/Update', data);
        };
        $scope.makeSigningAttorneyForAllBankruptcies = function () {
            saveService.updateItem($scope, '/Attorneys/MakeSigningAttorneyForAllBankruptcies');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('AttorneysCtrl', listAttorneys)
        .controller('AttorneyEditCtrl', editAttorney);
})();