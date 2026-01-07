(function () {
    var editCaseHistory = function ($scope, $routeParams, $location, editService) {
        var url = '/CaseHistory/Edit/' + $routeParams.id;
        $scope.filteredEvents = [];

        editService.getItem($scope, url, 'Case History', function () {
            $scope.filteredEvents = underscore.filter($scope.item.Events, function (x) {
                return x.EventCategory !== 'all';
            });
        });
    };
    angular.module('iMPACT.Controllers')
        .controller('CaseHistoryCtrl', editCaseHistory);
})();