(function () {
    var editSettingHistory = function ($scope, $routeParams, $location, editService) {
        var url = '/SettingHistory/Edit/' + $routeParams.id;
        $scope.filteredEvents = [];

        editService.getItem($scope, url, 'Setting History', function () {
            $scope.filteredEvents = underscore.filter($scope.item.Events, function (x) {
                return x.EventCategory !== 'all';
            });
        });
    };
    angular.module('iMPACT.Controllers')
        .controller('SettingHistoryCtrl', editSettingHistory);
})();