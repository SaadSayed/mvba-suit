(function () {
    var processMobileHomeLiens = function ($scope, editService, flash) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/GenerateSuitJudgmentAccountAuditReport', 'Audit Account-Suit Judgment References', function (response) {
            if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                flash.onEvent(response.Alert);
            } else {
                window.open('/DashBoard/DownloadSuitJudgmentAccountAuditReport', "_self");
            }
        });
    };

    angular.module('iMPACT.Controllers')
        .controller('AuditAccountSuitJudgmentReferencesCtrl', processMobileHomeLiens);
})();