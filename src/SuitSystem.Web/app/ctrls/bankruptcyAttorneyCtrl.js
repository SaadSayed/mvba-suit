(function () {
    var editBankruptcyAttorney = function ($scope, $routeParams, editService, deleteService, printService, saveService, queryService) {
        $scope.bankruptcyCaseId = $routeParams.caseId;
        var url = '/BankruptcyAttorneys/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Bankruptcy Attorney');

        $scope.saveBankruptcyAttorney = function () {
            var data = saveService.mapItem($scope.item.ContactDetails);
            data.Id = $scope.item.Id;
            data.Participants = $scope.item.Participants;
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ServiceType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ServiceType.SelectedValue)) {
                data.ServiceTypeKey = $scope.item.ServiceType.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Status)) {
                data.StatusKey = $scope.item.Status.SelectedKey;
            }
            saveService.updateItemWithData($scope, '/BankruptcyAttorneys/Update', data);
        };

        $scope.deleteBankruptcyAttorney = function () {
            deleteService.deleteItemAspx($scope, '/BankruptcyAttorneys/Delete', '/#/bankruptcy/'+$scope.item.BankruptcyCaseId);
        };

        $scope.onAttorneyChange = function () {
            if ($scope.item !== undefined) {
                var id = $scope.item.CommonBankruptcyAttorney.SelectedValue.Id;
                queryService.get($scope, '/BankruptcyAttorneys/GetCommonBankruptcyAttorney/' + id).then(function (response) {
                    $scope.item.ContactDetails = response;
                });
            }
        };
    };
    var newBankruptcyAttorney = function ($scope, $routeParams, editService, saveService, queryService) {
        $scope.bankruptcyCaseId = $routeParams.caseId;
        editService.getItem($scope, '/BankruptcyAttorneys/New/'+$scope.bankruptcyCaseId, 'New Bankruptcy Attorney');

        $scope.saveBankruptcyAttorney = function () {
            var data = saveService.mapItem($scope.item.ContactDetails);
            data.BankruptcyCaseId = $scope.item.BankruptcyCaseId;
            data.Participants = $scope.item.Participants;
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ServiceType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.ServiceType.SelectedValue)) {
                data.ServiceTypeKey = $scope.item.ServiceType.SelectedValue.Key;
            }
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Status)) {
                data.StatusKey = $scope.item.Status.SelectedKey;
            }
            saveService.createItemWithData($scope, '/BankruptcyAttorneys/Save', data, 'bankruptcyAttorney', function (response) {
                return '/bankruptcyAttorney/' + $scope.bankruptcyCaseId + '/' + response.Id + '/edit';
            });
        };

        $scope.onAttorneyChange = function () {
            if ($scope.item !== undefined) {
                var id = $scope.item.CommonBankruptcyAttorney.SelectedValue.Id;
                queryService.get($scope, '/BankruptcyAttorneys/GetCommonBankruptcyAttorney/' + id).then(function (response) {
                    $scope.item.ContactDetails = response;
                });
            }
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('BankruptcyAttorneyEditCtrl', editBankruptcyAttorney)
        .controller('BankruptcyAttorneyNewCtrl', newBankruptcyAttorney);
})();