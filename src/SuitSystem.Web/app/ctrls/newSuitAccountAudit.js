(function () {
    var newSuitAccountAudit = function ($scope, editService, flash) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/NewSuitAccountAudit', 'New Suit Account Audit', function (response) {
            if (flash.isError(response) || flash.isWarning(response)) {
                flash.onEvent(response);
            }
        });
    };

    angular.module('iMPACT.Controllers')
        .controller('NewSuitAccountAuditCtrl', newSuitAccountAudit);
})();