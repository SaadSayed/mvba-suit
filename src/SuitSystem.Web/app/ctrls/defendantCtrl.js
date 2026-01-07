(function () {
    var editDefendant = function ($scope, $routeParams, editService, saveService, deleteService, deactivateService, defendantService) {
        $scope.caseId = $routeParams.caseId;
        $scope.from = $routeParams.from;
        $scope.tractId = $routeParams.tractId;

        $scope.controls = {};

        $scope.onCapacityChange = function() {
            defendantService.onCapacityChange($scope);
        };

        $scope.onDefendantTypeChange = function() {
            defendantService.onDefendantTypeChange($scope);
        };

        $scope.onServiceTypeChange = function() {
            defendantService.onServiceTypeChange($scope);
        };

        $scope.onCommonServicePartyChange = function() {
            defendantService.onCommonServicePartyChange($scope);
        };

        $scope.onCommonDefendantChange = function() {
            defendantService.onCommonDefendantChange($scope);
        };

        $scope.parseAnswerDate = function(date) {
            return system.utilities.parseDate(date);
        };

        var url = '/Defendants/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Defendant');

        $scope.saveDefendant = function () {
            saveService.updateItemAndReload($scope, '/Defendants/Update');
        };

        $scope.canSaveDefendant = function () {
            if (defendantService.isLastNameBlank($scope.item, $scope.item.DefendantType)) {
                $scope.controls.showModal();
            }
            else {
                $scope.saveDefendant();
            }
        };

        $scope.deleteDefendant = function () {
            deleteService.deleteItem($scope, '/Defendants/Delete', 'suitCase/'+$scope.item.CaseId);
        };

        $scope.deactivateDefendant = function () {
            deactivateService.deactivateItem($scope, '/Defendants/Deactivate');
        };

        $scope.reactivateDefendant = function () {
            deactivateService.reactivateItem($scope, '/Defendants/Reactivate');
        };

        $scope.splitDefendantName = function() {
            defendantService.splitDefendantName($scope.item, $scope.item.DefendantType);
        };

        $scope.saveComment = function () {
            var data = {
                Id: $scope.item.CommentId,
                DefendantId: $scope.item.Id,
                CaseId: $scope.item.CaseId,
                Comment: $scope.item.Comment
            };
            saveService.updateItemWithDataAndReload($scope, '/Defendants/SaveComment', data);
        };

        $scope.addNewComment = function () {
            $scope.commentOperation = 'Add';
        };

        $scope.editComment = function (item) {
            $scope.commentOperation = 'Edit';
            $scope.item.Comment = item.EventDescription;
            $scope.item.CommentId = item.Id;
        };

        $scope.deleteComment = function (item) {
            var data = {
                Id: item.Id,
                EntityId: $scope.item.CaseId
            };
            deleteService.deleteDataAndReload(data, '/CaseHistory/DeleteComment');
        };
    };

    var sortDefendants = function ($scope, $routeParams, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        title.set('Order Defendants');
        $scope.searchFilter = function (defendant) {
            return listService.searchItem($scope, defendant);
        };

        queryService.get($scope, '/Defendants/ListActive/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
            $scope.itemId = $scope.caseId;
            $scope.itemKeys = system.sortable.getItemIds(response.Items);
        });

        $scope.sortUrl = "/Defendants/Sort";
    };

    var deactivateDefendants = function ($scope, $routeParams, flash, navigate, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        title.set('Deactivate Defendants');
        $scope.searchFilter = function (defendant) {
            return listService.searchItem($scope, defendant);
        };

        queryService.get($scope, '/Defendants/ListActive/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
        });

        $scope.deactivateSelectedDefendants = function () {
            var data = {
                Id: $scope.caseId,
                ItemIds: underscore.pluck(underscore.filter($scope.items, function(x) { return x.Selected; }), 'Id')
            };
            queryService.post($scope, "/Case/DeactivateSelectedDefendants", data).then(function (response) {
                flash.onRedirect(response);
                if (flash.isSuccess(response)) {
                    navigate.reload();
                }
            });
        };
    };

    var reactivateDefendants = function ($scope, $routeParams, flash, navigate, title, listService, queryService) {
        $scope.caseId = $routeParams.caseId;
        title.set('Reactivate Defendants');
        $scope.searchFilter = function (defendant) {
            return listService.searchItem($scope, defendant);
        };

        queryService.get($scope, '/Defendants/ListInactive/' + $scope.caseId).then(function (response) {
            $scope.isDeactivated = response.IsDeactivated;
            $scope.items = response.Items;
        });

        $scope.reactivateSelectedDefendants = function () {
            var data = {
                Id: $scope.caseId,
                ItemIds: underscore.pluck(underscore.filter($scope.items, function(x) { return x.Selected; }), 'Id')
            };
            queryService.post($scope, "/Case/ReactivateSelectedDefendants", data).then(function (response) {
                flash.onRedirect(response);
                if (flash.isSuccess(response)) {
                    navigate.reload();
                }
            });
        };
    };

    var newDefendant = function ($scope, $routeParams, editService, saveService, defendantService) {
        $scope.caseId = $routeParams.caseId;
        $scope.controls = {};

        $scope.onCapacityChange = function() {
            defendantService.onCapacityChange($scope);
        };

        $scope.onDefendantTypeChange = function() {
            defendantService.onDefendantTypeChange($scope);
        };

        $scope.onServiceTypeChange = function() {
            defendantService.onServiceTypeChange($scope);
        };

        $scope.onCommonServicePartyChange = function() {
            defendantService.onCommonServicePartyChange($scope);
        };

        $scope.onCommonDefendantChange = function() {
            defendantService.onCommonDefendantChange($scope);
        };

        var url = '/Defendants/New/' + $scope.caseId;
        editService.getItem($scope, url, 'New Defendant');

        $scope.saveDefendant = function () {
            saveService.createItem($scope, '/Defendants/Save', 'defendant', function (response) {
                return '/defendant/' + $scope.caseId + '/' + response.Id + '/edit';
            });
        };

        $scope.canSaveDefendant = function () {
            if (defendantService.isLastNameBlank($scope.item, $scope.item.DefendantType)) {
                $scope.controls.showModal();
            }
            else {
                $scope.saveDefendant();
            }
        };

        $scope.splitDefendantName = function() {
            defendantService.splitDefendantName($scope.item, $scope.item.DefendantType);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('DefendantEditCtrl', editDefendant)
        .controller('DefendantNewCtrl', newDefendant)
        .controller('DefendantsSortCtrl', sortDefendants)
        .controller('DefendantsDeactivateCtrl', deactivateDefendants)
        .controller('DefendantsReactivateCtrl', reactivateDefendants)
        ;
})();