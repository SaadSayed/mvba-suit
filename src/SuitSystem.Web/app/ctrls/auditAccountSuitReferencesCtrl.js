(function () {
    var processMobileHomeLiens = function ($scope, editService, flash) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/GenerateSuitAccountAuditReport', 'Audit Account-Suit References', function (response) {
            if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                flash.onEvent(response.Alert);
            } else {
                window.open('/DashBoard/DownloadSuitAccountAuditReport', "_self");
            }
        });
    };

    angular.module('iMPACT.Controllers')
        .controller('AuditAccountSuitReferencesCtrl', processMobileHomeLiens);
})();