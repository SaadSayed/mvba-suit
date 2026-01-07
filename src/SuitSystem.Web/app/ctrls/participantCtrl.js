(function () {
    var editParticipant = function ($scope, $routeParams, editService, saveService, deleteService, participantService) {
        $scope.bankruptcyCaseId = $routeParams.bankruptcyCaseId;
        $scope.from = $routeParams.from;
        $scope.tractId = $routeParams.tractId;

        $scope.onParticipantChange = function() {
            participantService.onParticipantChange($scope);
        };

        $scope.onCommonTrusteeChange = function () {
            participantService.onCommonTrusteeChange($scope);
        };

        var url = '/Participants/Edit/' + $routeParams.id;
        editService.getItem($scope, url, 'Edit Participant');

        $scope.saveParticipant = function () {
            saveService.updateItem($scope, '/Participants/Update');
        };

        $scope.deleteParticipant = function () {
            deleteService.deleteItemAspx($scope, '/Participants/Delete', '/#/bankruptcy/'+$scope.item.BankruptcyCaseId);
        };
    };

    var newParticipant = function ($scope, $routeParams, editService, saveService, participantService) {
        $scope.bankruptcyCaseId = $routeParams.bankruptcyCaseId;
        $scope.participantType = $routeParams.participantType;

        $scope.onParticipantChange = function() {
            participantService.onParticipantChange($scope);
        };

        $scope.onCommonTrusteeChange = function () {
            participantService.onCommonTrusteeChange($scope);
        };

        var url = '/Participants/New/' + $scope.bankruptcyCaseId + '/'+$scope.participantType;
        editService.getItem($scope, url, 'New Participant');

        $scope.saveParticipant = function () {
            saveService.createItem($scope, '/Participants/Save', 'participant', function (response) {
                return '/participant/' + $scope.bankruptcyCaseId + '/' + response.Id + '/edit';
            });
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('ParticipantEditCtrl', editParticipant)
        .controller('ParticipantNewCtrl', newParticipant);
})();