(function () {
    var processMobileHomeLiens = function ($scope, editService, flash) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/GenerateBankruptcyAccountAuditReport', 'Audit Account-Bankruptcy References', function (response) {
            if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                flash.onEvent(response.Alert);
            } else {
                window.open('/DashBoard/DownloadBankruptcyAccountAuditReport', "_self");
            }
        });
    };

    angular.module('iMPACT.Controllers')
        .controller('AuditAccountBankruptcyReferencesCtrl', processMobileHomeLiens);
})();