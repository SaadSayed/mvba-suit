angular.module('directives.iMPACT')
    .controller('removeHoldCtrl', function ($scope, queryService) {
        $scope.removeHolds = function () {
            var data = $scope.getCheckedAccounts();
            data.ApplyToAllAccountsForThisOwner = $scope.item.AddHold.ApplyToAllAccountsForThisOwner;
            data.HoldType = $scope.item.AddHold.RemoveHoldType.SelectedValue.Key;
            queryService.post2($scope, '/Accounts/RemoveOneOrAllHoldsFromMultipleAccounts', data, function () {
                system.utilities.closeModal('removeHold');
            });
        };
    })
    .directive('removeHold', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/removeHold.tpl.html?' + window.impactVersion;
            },
            controller: 'removeHoldCtrl'
        };
    });