(function () {
    var newClaimant = function ($scope, $routeParams, editService, queryService, navigate, flash, $window, saveService) {
        var url = '/Claimant/New/' + $routeParams.id;
        $scope.action = 'new';

        editService.getItem($scope, url, 'Add New Claimant');

        $scope.saveClaimant = function () {
            saveService.updateItem($scope, '/Claimant/Update');
        };

        $scope.selectJurisdictionsForCounty = function () {
            queryService.post($scope, '/Claimant/SelectJurisdictionsForCounty', $scope.item).then(function (response) {
                if (flash.isError(response.Alert)) {
                    flash.onEvent(response.Alert);
                } else {
                    $scope.item.Jurisdictions = response.JurisdictionsForCounty;
                }
            });
        };

        $scope.listRelatedJurisdictions = function () {
            queryService.get($scope, '/Claimant/GetRelatedJurisdictions/'+ $routeParams.id).then(function (response) {
                if (flash.isError(response.Alert)) {
                    flash.onEvent(response.Alert);
                } else {
                    $scope.item.Jurisdictions = response.JurisdictionsForCounty;
                }
            });
        };

        $scope.saveClaimant = function () {
            saveService.updateItem($scope, '/Claimant/Save', function() {
                navigate.toUrl("/bankruptcy/"+$routeParams.id);
            });
        };
    };

    var editClaimant = function ($scope, $routeParams, editService, saveService, deleteService, deactivateService) {
        var url = '/Claimant/Edit/' + $routeParams.id;
        $scope.action = 'edit';
        $scope.editClaimantComment = false;

        editService.getItem($scope, url, 'Edit Claimant');

        $scope.saveClaimant = function () {
            saveService.updateItemAndReload($scope, '/Claimant/Update');
        };

        $scope.deleteClaimant = function () {
            deleteService.deleteItemAspx($scope, '/Claimant/Delete', '/#/bankruptcy/'+ $scope.item.BankruptcyCaseId);
        };

        $scope.deactivateClaimant = function () {
            deactivateService.deactivateItem($scope, '/Claimant/Deactivate');
        };

        $scope.reactivateClaimant = function () {
            deactivateService.reactivateItem($scope, '/Claimant/Reactivate');
        };

        $scope.editComment = function(item) {
            $scope.editClaimantComment = true;
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('ClaimantNewCtrl', newClaimant)
        .controller('ClaimantEditCtrl', editClaimant);
})();