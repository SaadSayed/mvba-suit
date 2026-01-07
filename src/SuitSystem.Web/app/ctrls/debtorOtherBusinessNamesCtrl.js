(function () {
    var editDebtorOtherBusinessNames = function ($scope, $routeParams, editService, saveService) {
        var url = '/DebtorOtherBusinessNames/Edit/' + $routeParams.bankruptcyCaseId;
        editService.getItem($scope, url, 'Edit Other Business Names');

        $scope.saveParticipant = function () {
            saveService.updateItemAndReload($scope, '/DebtorOtherBusinessNames/Update');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('DebtorOtherBusinessNameEditCtrl', editDebtorOtherBusinessNames);
})();