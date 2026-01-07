(function () {
    var listActivity = function ($scope, editService, $window, $timeout) {
        editService.getItem($scope, '/Case/Activity', 'Recent Suit Activity');

        $timeout(function() { $window.location.reload(); }, 60000);

        $scope.parseRequestDate = function (date) {
            return system.utilities.parseDate(date);
        };
    };

    
    angular.module('iMPACT.Controllers')
        .controller('SuitActivityCtrl', listActivity);
})();