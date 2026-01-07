(function () {
    var auditSuitsInSqlServerVsSuitsInRavenDbCtrl = function ($scope, editService, flash) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/AuditSuitsInSqlServerVsSuitsInRavenDb', 'Audit Suits in SqlServer vs Suits in RavenDB', function (response) {
            if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                flash.onEvent(response.Alert);
            }
            $scope.item = response;
        });
    };

    angular.module('iMPACT.Controllers')
        .controller('AuditSuitsInSqlServerVsSuitsInRavenDbCtrl', auditSuitsInSqlServerVsSuitsInRavenDbCtrl);
})();