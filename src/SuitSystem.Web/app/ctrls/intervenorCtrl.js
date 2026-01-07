(function () {
    var editIntervenor = function ($scope, $routeParams, saveService, partyService, navigate) {
        $scope.caseId = $routeParams.caseId;
        $scope.party = 'intervenor';
        $scope.showNonMvbaClientSection = true;

        var url = '/Intervenors/Edit/' + $routeParams.id;

        partyService.getItem($scope, url, 'Edit Intervenor');

        $scope.saveParty = function () {
            saveService.updateItem($scope, '/Intervenors/Update', function() {
                navigate.to("/" + item.PartyType.SelectedKey + "/" + $scope.caseId + "/" + $scope.item.Id + "/edit");
            });
        };

        $scope.isNonMvbaClient = function () {
            partyService.isNonMvbaClient($scope);
        };

        $scope.updateParty = function () {
            partyService.updatePartyName($scope);
        };

        $scope.deleteParty = function () {
            partyService.deleteParty($scope, '/Intervenors/Delete');
        };

        $scope.updatePartyType = function (partyType) {
            $scope.item.SelectedPartyType = partyType.Value;
        };
    };

    var sortIntervenors = function ($scope, $routeParams, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.partyType = "Intervenor";
        title.set('Order Intervenors');
        $scope.searchFilter = function (defendant) {
            return listService.searchItem($scope, defendant);
        };

        queryService.get($scope, '/Intervenors/List/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.itemId = $scope.caseId;
            $scope.itemKeys = system.sortable.getItemIds(response.Items);
        });

        $scope.sortUrl = "/Intervenors/Sort";
    };

    var newIntervenor = function ($scope, $routeParams, partyService) {
        $scope.caseId = $routeParams.caseId;
        $scope.showNonMvbaClientSection = true;

        var url = '/Intervenors/New/' + $scope.caseId;

        partyService.getItem($scope, url, 'New Intervenor');

        $scope.saveParty = function () {
            partyService.createParty($scope, '/Intervenors/Save', 'intervenor');
        };

        $scope.isNonMvbaClient = function () {
            partyService.isNonMvbaClient($scope);
        };

        $scope.updateParty = function () {
            partyService.updatePartyName($scope);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('IntervenorEditCtrl', editIntervenor)
        .controller('IntervenorNewCtrl', newIntervenor)
        .controller('IntervenorsSortCtrl', sortIntervenors);
})();