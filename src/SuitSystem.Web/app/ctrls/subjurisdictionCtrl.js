(function () {
    var editSubjurisdiction = function ($scope, $routeParams, editService, saveService, deactivateService, queryService, navigate, flash) {
        var url = '/Subjurisdictions/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit subjurisdiction', function() {
            $scope.itemId = $scope.item.Id;
            $scope.itemKeys = system.sortable.getItemKeys($scope.item.SelectedBucketPriorities);
        });

        $scope.saveSubjurisdiction = function () {
            saveService.updateItemAndReload($scope, '/Subjurisdictions/Update');
        };

        $scope.deactivateSubjurisdiction = function () {
            deactivateService.deactivateItem($scope, '/Subjurisdictions/Deactivate');
        };

        $scope.reactivateSubjurisdiction = function () {
            deactivateService.reactivateItem($scope, '/Subjurisdictions/Reactivate');
        };

        $scope.addCollectionFee = function () {
            var data = saveService.mapItem($scope.model);
            data.Id = $scope.item.Id;
            data.Validation = $scope.model.Validation;

            queryService.postWithValidation($scope, '/Subjurisdictions/AddCollectionFee', data, function (response) {
                flash.onRedirect(response.Alert);
                $scope.CollectionFees = response.CollectionFees;
                system.utilities.closeModal("addCollectionFeeModal");
                navigate.reload();
            });
        };

        $scope.deleteCollectionFee = function (rate) {
            var data = {
                Id: rate.Id
            };
            queryService.post2($scope, '/Subjurisdictions/DeleteCollectionFee', data, function (response) {
                flash.onRedirect(response.Alert);
                $scope.CollectionFees = response.CollectionFees;
                navigate.reload();
            });
        };
    };

    var newSubjurisdiction = function ($scope, $routeParams, editService, saveService) {
        editService.getItem($scope, '/Subjurisdictions/New/'+$routeParams.jurisdictionId, 'New Subjurisdiction');

        $scope.saveSubjurisdiction = function () {
            saveService.createItem($scope, '/Subjurisdictions/Save', 'subjurisdiction', function (response) {
                return '/subjurisdiction/' + response.JurisdictionId + '/' + response.Id + '/edit';
            });
        };
    };

    var sortSubjurisdictions = function ($scope, $routeParams, title, listService, queryService) {
        $scope.jurisdictionKey = $routeParams.jurisdictionKey;

        title.set('Order Subjurisdictions');
        $scope.searchFilter = function (subjurisdiction) {
            return listService.searchItem($scope, subjurisdiction);
        };

        queryService.get($scope, '/Subjurisdictions/List/' + $scope.jurisdictionKey).then(function (response) {
            $scope.jurisdictionName = response.Name;
            $scope.items = response.Items;
            $scope.itemId = $scope.jurisdictionKey;
            $scope.itemKeys = system.sortable.getItemIds(response.Items);
        });

        $scope.sortUrl = "/Subjurisdictions/Sort";
    };

    var deactivateSubjurisdictions = function ($scope, $routeParams, flash, navigate, title, listService, queryService) {
        $scope.jurisdictionKey = $routeParams.jurisdictionKey;
        title.set('Deactivate Subjurisdictions');
        $scope.searchFilter = function (subjurisdiction) {
            return listService.searchItem($scope, subjurisdiction);
        };

        queryService.get($scope, '/Subjurisdictions/List/' + $scope.jurisdictionKey).then(function (response) {
            $scope.items = response.Items;
        });

        $scope.deactivateSelectedSubjurisdictions = function () {
            var data = {
                Key: $scope.jurisdictionKey,
                ItemIds: underscore.pluck(underscore.filter($scope.items, function(x) { return x.Selected; }), 'SubjurisdictionId')
            };
            queryService.post($scope, "/Jurisdictions/DeactivateSelectedSubjurisdictions", data).then(function (response) {
                flash.onRedirect(response);
                if (flash.isSuccess(response)) {
                    navigate.reload();
                }
            });
        };
    };

    angular.module('iMPACT.Controllers')
        .controller('SubjurisdictionEditCtrl', editSubjurisdiction)
        .controller('SubjurisdictionNewCtrl', newSubjurisdiction)
        .controller('SubjurisdictionsSortCtrl', sortSubjurisdictions)
        .controller('SubjurisdictionsDeactivateCtrl', deactivateSubjurisdictions)
    ;
})();