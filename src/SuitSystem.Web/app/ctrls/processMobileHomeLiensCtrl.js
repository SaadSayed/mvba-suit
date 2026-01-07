(function () {
    var processMobileHomeLiens = function ($scope, editService, flash) {
        $scope.isDuplicateSuitsPage = true;
        editService.getItem($scope, '/DashBoard/ProcessMobileHomeLiens', 'Process Mobile Home Liens', function (response) {
            if (flash.isError(response.Alert) || flash.isWarning(response.Alert)) {
                flash.onEvent(response.Alert);
            }
        });
    };

    angular.module('iMPACT.Controllers')
        .controller('ProcessMobileHomeLiensCtrl', processMobileHomeLiens);
})();