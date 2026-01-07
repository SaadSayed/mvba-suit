(function () {
    var listPenaltyAndInterestRates = function ($scope, listService) {
        $scope.searchFilter = function (penaltyAndInterestRate) {
            return listService.searchItem($scope, penaltyAndInterestRate);
        };

        $scope.listPenaltyAndInterestRates = function () {
            listService.getItems($scope, '/PenaltyAndInterestRates/List', 'Penalty And Interest Rate List');
        };

        $scope.listPenaltyAndInterestRates();
    };
    var editPenaltyAndInterestRate = function ($scope, $routeParams, editService, saveService) {
        var url = '/PenaltyAndInterestRates/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Penalty And Interest Rate');

        $scope.savePenaltyAndInterestRate = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.InterestCalcType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.InterestCalcType.SelectedValue)) {
                data.InterestCalcTypeKey = $scope.item.InterestCalcType.Key;
            }
            saveService.updateItemWithData($scope, '/PenaltyAndInterestRates/Update', data);
        };
    };
    var newPenaltyAndInterestRate = function ($scope, editService, saveService) {
        editService.getItem($scope, '/PenaltyAndInterestRates/New/', 'New Penalty And Interest Rate');

        $scope.savePenaltyAndInterestRate = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.InterestCalcType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.InterestCalcType.SelectedValue)) {
                data.InterestCalcTypeKey = $scope.item.InterestCalcType.Key;
            }
            saveService.createItemWithData($scope, '/PenaltyAndInterestRates/Save', data, 'penaltyAndInterestRate');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('PenaltyAndInterestRatesCtrl', listPenaltyAndInterestRates)
        .controller('PenaltyAndInterestRateEditCtrl', editPenaltyAndInterestRate)
        .controller('PenaltyAndInterestRateNewCtrl', newPenaltyAndInterestRate)
        ;
})();