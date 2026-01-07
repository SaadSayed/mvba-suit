angular.module('directives.iMPACT')
    .controller('addHoldCtrl', function ($scope, dataLoadService) {
        $scope.addHoldsToAccounts = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AddHold.Request.EnterprisePropertyAccountId)) {
                $scope.alert = null;
                var requestData = {
                    HoldKey: undefined,
                    HoldDate: $scope.item.AddHold.HoldDate,
                    ApplyToAllAccountsForThisOwner: $scope.item.AddHold.ApplyToAllAccountsForThisOwner,
                    EnterprisePropertyAccountId: $scope.item.AddHold.Request.EnterprisePropertyAccountId
                };

                if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AddHold.HoldType) &&
                    system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AddHold.HoldType.SelectedValue)) {
                    requestData.HoldKey = $scope.item.AddHold.HoldType.SelectedValue.Key;
                }

                dataLoadService.save($scope, requestData, '/Accounts/SaveHold', function () {
                    dataLoadService.load($scope, $scope.item.AddHold.Request);
                    system.utilities.closeModal('addHold');
                });
            } else {
                var data = $scope.getCheckedAccounts();
                if ($scope.item.AddHold === undefined) {
                    $scope.item.AddHold = {};
                }
                $scope.item.AddHold.Request = {
                    EnterprisePropertyAccountIds: data.EnterprisePropertyAccountIds
                };

                var requestData2 = {
                    HoldKey: undefined,
                    HoldDate: $scope.item.AddHold.HoldDate,
                    ApplyToAllAccountsForThisOwner: $scope.item.AddHold.ApplyToAllAccountsForThisOwner,
                    EnterprisePropertyAccountIds: data.EnterprisePropertyAccountIds
                };

                if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AddHold.HoldType) &&
                    system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AddHold.HoldType.SelectedValue)) {
                    requestData2.HoldKey = $scope.item.AddHold.HoldType.SelectedValue.Key;
                }

                dataLoadService.save($scope, requestData2, '/Accounts/SaveHoldsForMultipleAccounts', function () {
                    system.utilities.closeModal('addHold');
                });
            }
        };

    })
    .directive('addHold', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/addHold.tpl.html?' + window.impactVersion;
            },
            controller: 'addHoldCtrl'
        };
    });