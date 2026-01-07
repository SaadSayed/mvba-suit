(function () {
    var editPlaintiff = function ($scope, $routeParams, saveService, partyService, navigate) {
        $scope.caseId = $routeParams.caseId;
        $scope.party = 'plaintiff';
        $scope.showNonMvbaClientSection = true;

        var url = '/Plaintiffs/Edit/' + $routeParams.id;

        partyService.getItem($scope, url, 'Edit Plaintiff');

        $scope.saveParty = function () {
            saveService.updateItem($scope, '/Plaintiffs/Update', function() {
                navigate.to("/"+ $scope.item.PartyType.SelectedKey +"/"+$scope.caseId+"/"+$scope.item.Id+"/edit");
            });
        };

        $scope.isNonMvbaClient = function () {
            partyService.isNonMvbaClient($scope);
        };

        $scope.updateParty = function () {
            partyService.updatePartyName($scope);
        };

        $scope.deleteParty = function () {
            partyService.deleteParty($scope, '/Plaintiffs/Delete');
        };

        $scope.updatePartyType = function (partyType) {
            $scope.item.SelectedPartyType = partyType.Value;
        };
    };

    var sortPlaintiffs = function ($scope, $routeParams, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.partyType = "Plaintiff";
        title.set('Order Plaintiffs');
        $scope.searchFilter = function (defendant) {
            return listService.searchItem($scope, defendant);
        };

        queryService.get($scope, '/Plaintiffs/List/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.itemId = $scope.caseId;
            $scope.itemKeys = system.sortable.getItemIds(response.Items);
        });

        $scope.sortUrl = "/Plaintiffs/Sort";
    };


    var newPlaintiff = function ($scope, $routeParams, partyService) {
        $scope.caseId = $routeParams.caseId;
        $scope.showNonMvbaClientSection = true;

        var url = '/Plaintiffs/New/' + $scope.caseId;

        partyService.getItem($scope, url, 'New Plaintiff');

        $scope.saveParty = function () {
            partyService.createParty($scope, '/Plaintiffs/Save', 'plaintiff');
        };

        $scope.isNonMvbaClient = function () {
            partyService.isNonMvbaClient($scope);
        };

        $scope.updateParty = function () {
            partyService.updatePartyName($scope);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('PlaintiffEditCtrl', editPlaintiff)
        .controller('PlaintiffNewCtrl', newPlaintiff)
        .controller('PlaintiffsSortCtrl', sortPlaintiffs);
})();