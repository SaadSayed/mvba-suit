(function () {
    var editCaseFee = function ($scope, $routeParams, editService, queryService, saveService, deleteService) {
        $scope.caseId = $routeParams.caseId;

        var url = '/CaseFee/Edit/' + $routeParams.id;
        $scope.action = 'edit';

        editService.getItem($scope, url, 'Edit Case Fee');

        $scope.saveCaseFee = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.CaseFeeType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.CaseFeeType.SelectedValue)) {
                data.CaseFeeTypeKey = $scope.item.CaseFeeType.SelectedValue.Key;
            }
            saveService.updateItemWithData($scope, '/CaseFee/Update', data);
        };

        $scope.getCaseFeeDetails = function (selectedValue) {
            var data = {
                CaseFeeType : selectedValue.Key
            };
            queryService.post2($scope, '/CaseFee/GetCaseFeeDetails', data, function(response) {
                $scope.item.Description = response.Description;
                $scope.item.Payee = response.Payee;
            });
        };

        $scope.deleteCaseFee = function () {
            deleteService.deleteItem($scope, '/CaseFee/Delete', 'suitCase/' + $scope.caseId);
        };
    };

    var newCaseFee = function ($scope, $routeParams, editService, queryService, saveService) {
        $scope.caseId = $routeParams.caseId;

        editService.getItem($scope, '/CaseFee/New/'+$scope.caseId, 'New Case Fee');

        $scope.getCaseFeeDetails = function (selectedValue) {
            var data = {
                CaseFeeType : selectedValue.Key
            };
            queryService.post2($scope, '/CaseFee/GetCaseFeeDetails', data, function(response) {
                $scope.item.Description = response.Description;
                $scope.item.Payee = response.Payee;
            });
        };

        $scope.saveCaseFee = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.CaseFeeType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.CaseFeeType.SelectedValue)) {
                data.CaseFeeTypeKey = $scope.item.CaseFeeType.SelectedValue.Key;
            }

            saveService.createItemWithData($scope, '/CaseFee/Save', data, 'case fee', function (response) {
                return '/caseFee/' + $scope.caseId + '/' + response.Id + '/edit';
            });
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('CaseFeeEditCtrl', editCaseFee)
        .controller('CaseFeeNewCtrl', newCaseFee);
})();