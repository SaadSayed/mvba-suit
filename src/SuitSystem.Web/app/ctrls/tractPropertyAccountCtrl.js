(function () {
    var editTractPropertyAccount = function ($scope, $routeParams, flash, navigate, editService, saveService, deleteService, deactivateService) {
        $scope.controls = {};
        $scope.edit = false;
        $scope.caseId = $routeParams.caseId;
        $scope.tractId = $routeParams.tractId;

        var url = '/TractPropertyAccount/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Tract Property Account');

        $scope.savePropertyAccount = function () {
            saveService.updateItemAndReload($scope, '/TractPropertyAccount/Update');
        };

        $scope.deleteTractPropertyAccount = function () {
            deleteService.deleteItem($scope, '/TractPropertyAccount/Delete', '/tract/'+ $scope.caseId +'/'+ $scope.tractId + '/edit');
        };

        $scope.addNewPropertyAccount = function() {
            if ($scope.item.HasJudgment) {
                flash.onEvent($scope.item.NoNewPropertyAccountAlert);
            } else {
                navigate.to('tractPropertyAccount/' + $scope.caseId + '/' + $scope.tractId + '/new');
            }
        };

        $scope.deactivateTractPropertyAccount = function () {
            deactivateService.deactivateItem($scope, '/TractPropertyAccount/Deactivate');
        };

        $scope.reactivateTractPropertyAccount = function () {
            deactivateService.reactivateItem($scope, '/TractPropertyAccount/Reactivate');
        };

        $scope.showJudgmentTaxRecords = function() {
            $scope.item.ShowJudgmentTaxRecords = true;
        };

        $scope.hideJudgmentTaxRecords = function() {
            $scope.item.ShowJudgmentTaxRecords = false;
        };
    };

    var newTractPropertyAccount = function ($scope, $routeParams, flash, navigate, editService, queryService, saveService) {
        $scope.caseId = $routeParams.caseId;
        $scope.tractId = $routeParams.tractId;

        var url = '/TractPropertyAccount/New/' + $scope.tractId;
        editService.getItem($scope, url, 'New Tract Property Account', function(response) {
            if (response.HasJudgment) {
                flash.onRedirect(response.NoNewPropertyAccountAlert);
                navigate.to('tract/' + $scope.caseId + '/' + $scope.tractId + '/edit');
            }
        });

        $scope.savePropertyAccount = function () {
            saveService.createItem($scope, '/TractPropertyAccount/Save', 'tractPropertyAccount', function (response) {
                return '/tractPropertyAccount/' + $scope.caseId + '/' + $scope.tractId + '/' + response.Id + '/edit';
            });
        };

        $scope.convertBatchPropertyAccount = function(enterprisePropertyAccountId) {
            var data = {
                TractId: $scope.item.TractId,
                EnterprisePropertyAccountId: enterprisePropertyAccountId
            };
            queryService.post2($scope,
                '/TractPropertyAccount/PopulatePropertyAccount',
                data,
                function(response) {
                    $scope.item = response;
                    $scope.controls.closeModal();
                });
        };

        $scope.convertBatchPropertyAccountFromList = function() {
            $scope.convertBatchPropertyAccount($scope.item.BatchJurisdiction.SelectedValue.Key);
        };

        $scope.convertBatchPropertyAccountFromSearch = function() {
            if ($scope.controls.EnterprisePropertyAccountIds.length > 0) {
                $scope.convertBatchPropertyAccount($scope.controls.EnterprisePropertyAccountIds[0]);
            }
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('TractPropertyAccountEditCtrl', editTractPropertyAccount)
        .controller('TractPropertyAccountNewCtrl', newTractPropertyAccount);
})();