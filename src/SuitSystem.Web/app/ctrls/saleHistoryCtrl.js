(function () {
    var editSaleHistory = function ($scope, $routeParams, $location, title, editService) {
        var url = '/SaleHistory/Edit/' + $routeParams.id;
        $scope.filteredEvents = [];

        editService.getItem($scope, url, 'Sale History', function () {
            title.set('Sale History - ' + $scope.item.Details);
            $scope.filteredEvents = underscore.filter($scope.item.Events, function (x) {
                return x.EventCategory !== 'all';
            });
        });
    };
    angular.module('iMPACT.Controllers')
        .controller('SaleHistoryCtrl', editSaleHistory);
})();