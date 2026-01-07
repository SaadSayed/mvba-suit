(function () {
    var listMappers = function ($scope, $routeParams, $window, flash, navigate, listService, queryService, saveService, deleteService) {
        $scope.jurisdictionKey = $routeParams.id;
        $scope.clientSoftwareType = $routeParams.client;
        $scope.mappingCodeType = $routeParams.mappingCodeType;
        $scope.action = 'list';

        $scope.searchFilter = function (mappingCode) {
            return listService.searchItem($scope, mappingCode);
        };

        $scope.sort = {
            column: "TheirCode",
            descending: false
        };

        var url = '/JurisdictionDataloadCodeMappers/MappingCodeTypeList/' + $scope.jurisdictionKey + '/' + $scope.clientSoftwareType + '/' + $routeParams.mappingCodeType;
        queryService.get($scope, url).then(function(response) {
            $scope.item = response;
            $scope.items = response.Items;
            $scope.action = 'list';
        });

        $scope.updateMappingCodeList = function() {
            $window.location.href = '/#/jurisdictionCodeMappers/'+ $scope.jurisdictionKey + '/' + $scope.clientSoftwareType + '/' + $scope.item.MappingCode.SelectedValue.Key + '/list';
        };

        $scope.editTheirCode = function(listItem) {
            $scope.listItem = listItem;
            $scope.theirCode = listItem.TheirCode;
        };

        $scope.updateTheirCode = function(listItem) {
            var data = listItem;
            data.JurisdictionDataloadCodeKey = $scope.item.Id;
            data.MappingCodeType = $scope.item.MappingCode.SelectedValue.Key;
            data.TheirCode = $scope.theirCode;
            queryService.post($scope, "/JurisdictionDataloadCodeMappers/UpdateTheirCode", data).then(function(response) {
                flash.onRedirect(response);
                navigate.reload();
            });
        };

        $scope.updateMappingCode = function(listItem) {
            listItem.ShowEdit = false;
        };

        $scope.deleteMappingCodes = function () {
            deleteService.deleteItems($scope, '/JurisdictionDataloadCodeMappers/DeleteMultiple', function(data) {
                data.Id = $scope.jurisdictionKey;
            }, function () {
                navigate.reload();
                $scope.updateMappingCodeList();
            });
        };

        $scope.editMappingCodes = function() {
            $scope.action = 'edit';
        };

        $scope.newMappingCodes = function() {
            $scope.action = 'new';
        };

        $scope.cancelMappingCodes = function() {
            $scope.action = 'list';
        };

        $scope.updateMappingCodes = function() {
            var data = {
                Id: $scope.item.Id,
                MappingCodeType: $scope.item.MappingCode.SelectedValue.Key,
                ClientSoftwareType: $scope.item.ClientSoftwareType,
                Items: []
            };
            angular.forEach($scope.item.UpdatedItems, function(value) {
                $scope.validate(value.ClassName);
                data.Items.push(value);
            });
            saveService.updateItemWithData($scope, '/JurisdictionDataloadCodeMappers/Update', data, function(response) {
                $scope.cancelMappingCodes();
                navigate.reload();
                $scope.updateMappingCodeList();
                flash.onRedirect(response);
            });
        };

        $scope.saveMappingCodes = function() {
            var data = {
                Id: $scope.item.Id,
                ClientSoftwareType: $scope.item.ClientSoftwareType,
                Item: $scope.item.NewItem
            };
            $scope.validate(data.Item.ClassName, function() {
                saveService.updateItemWithData($scope, '/JurisdictionDataloadCodeMappers/Save', data, function (response) {
                    $scope.cancelMappingCodes();
                    navigate.reload();
                    $scope.updateMappingCodeList();
                    flash.onRedirect(response);
                });
            });
        };

        $scope.addToUpdatedList = function(listItem) {
            if (system.utilities.isUndefinedOrNull($scope.item.UpdatedItems)) {
                $scope.item.UpdatedItems = [];
            }
            angular.forEach($scope.item.UpdatedItems, function(value, index) {
                if (value.TheirCode === listItem.TheirCode) {
                    $scope.item.UpdatedItems.splice(index, 1);
                }
            });
            $scope.item.UpdatedItems.push(listItem);
        };

        $scope.updateOurCode = function(listItem) {
            if (!system.utilities.isUndefinedOrNull($scope.item.OurCodeOptions)) {
                if (system.utilities.isUndefinedOrNullOrEmpty(listItem.OurCodeOption)) {
                    listItem.OurCode = null;
                } else {
                    listItem.OurCode = listItem.OurCodeOption.Key;
                }
            }
        };
        $scope.updateOurCodeAndAddToUpdatedList = function(listItem) {
            $scope.updateOurCode(listItem);
            $scope.addToUpdatedList(listItem);
        };

        $scope.updateOurOtherCode = function(listItem) {
            if (!system.utilities.isUndefinedOrNull($scope.item.OurOtherCodeOptions)) {
                if (system.utilities.isUndefinedOrNullOrEmpty(listItem.OurOtherCodeOption)) {
                    listItem.OurOtherCode = null;
                } else {
                    listItem.OurOtherCode = listItem.OurOtherCodeOption.Key;
                }
            }
        };
        $scope.updateOurOtherCodeAndAddToUpdatedList = function(listItem) {
            $scope.updateOurOtherCode(listItem);
            $scope.addToUpdatedList(listItem);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('JurisdictionDataloadCodeMapperListCtrl', listMappers);
})();