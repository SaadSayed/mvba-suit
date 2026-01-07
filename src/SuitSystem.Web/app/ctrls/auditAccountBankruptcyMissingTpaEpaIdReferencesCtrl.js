(function () {
    var processMobileHomeLiens = function ($scope, editService, flash) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/GenerateBankruptcyAccountMissingTpaEpaIdAuditReport', 'Audit Audit Account-Bankruptcy Missing Tpa EpaId References', function (response) {
            if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                flash.onEvent(response.Alert);
            } else {
                window.open('/DashBoard/DownloadBankruptcyAccountMissingTpaEpaIdAuditReport', "_self");
            }
        });
    };

    angular.module('iMPACT.Controllers')
        .controller('AuditAccountBankruptcyMissingTpaEpaIdReferencesCtrl', processMobileHomeLiens);
})();