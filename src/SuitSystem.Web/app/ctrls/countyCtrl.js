(function () {
    var listCounties = function ($scope, listService) {
        $scope.searchFilter = function (county) {
            return listService.searchItem($scope, county);
        };

        listService.getItems($scope, '/Counties/List', 'County List');
    };

    var editCounty = function ($scope, $routeParams, editService, saveService, queryService) {
        $scope.showEFileConfiguration = false;
        $scope.editEFileConfig = false;
        $scope.editEFileConfigPartyType = false;
        $scope.editEFileConfigFilingType = false;

        $scope.pageUrl = '/Counties/Edit/' + $routeParams.id;
        editService.getItem($scope, $scope.pageUrl, 'Edit County');

        $scope.saveCounty = function () {
            saveService.updateItem($scope, '/Counties/Update');
        };

        $scope.refreshCodes = function () {
            saveService.updateItem($scope, '/Counties/RefreshCodesForCounty');
        };

        $scope.displayEFileConfiguration = function () {
            queryService.getWithOrWithoutError($scope, '/Counties/EditEFilingConfig/' + $routeParams.id).then(function(response) {
                $scope.item.EFilingConfig = response;
                $scope.showEFileConfiguration = true;
            });
        };
    };

    var configureCourts = function ($scope, $routeParams, editService) {
        $scope.editEFileConfig = false;
        $scope.editEFileConfigPartyType = false;
        $scope.editEFileConfigFilingType = false;

        $scope.pageUrl = '/Counties/ConfigureCourts/' + $routeParams.id;
        editService.getItem($scope, $scope.pageUrl, 'Configure Courts', function() {
            $scope.title2 =  $scope.item.CountyName + ' County';
            $scope.link2 =  'county/'+$scope.item.Id+'/edit';
        });

        $scope.updateCourts = function () {
            $scope.item.EFilingConfig.StateCourtIds = underscore.pluck($scope.item.StateCourt.SelectedValues, 'Id');
        };
    };

    var sortJurisdictions = function ($scope, $routeParams, editService) {
        $scope.jurisdictionKey = $routeParams.id;
        $scope.pageUrl = '/Counties/ListJurisdictions/' + $routeParams.id;

        editService.getItem($scope, $scope.pageUrl, 'Sort Jurisdictions', function() {
            $scope.jurisdictionName = $scope.item.JurisdictionName;
            $scope.items = $scope.item.Jurisdictions;
            $scope.itemId = $scope.item.Id;
            $scope.itemKeys = system.sortable.getItemKeys($scope.items);
        });

        $scope.sortUrl = "/Jurisdictions/Sort";
    };

    angular.module('iMPACT.Controllers')
        .controller('CountiesCtrl', listCounties)
        .controller('CountyEditCtrl', editCounty)
        .controller('CountyConfigureCtrl', configureCourts)
        .controller('CountyJurisdictionsCtrl', sortJurisdictions);
})();