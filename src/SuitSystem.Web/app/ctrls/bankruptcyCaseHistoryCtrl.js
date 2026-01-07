(function () {
    var editBankruptcyCaseHistory = function ($scope, $routeParams, $location, editService) {
        var url = '/BankruptcyCaseHistory/Edit/' + $routeParams.id;
        $scope.filteredEvents = [];

        editService.getItem($scope, url, 'Bankruptcy Case History', function () {
            $scope.filteredEvents = underscore.filter($scope.item.Events, function (x) {
                return x.EventCategory !== 'all';
            });
        });
    };
    angular.module('iMPACT.Controllers')
        .controller('BankruptcyCaseHistoryCtrl', editBankruptcyCaseHistory);
})();