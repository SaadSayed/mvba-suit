angular.module('directives.iMPACT')
    .controller('addReturnCtrl', function ($scope, queryService, dataLoadService, flash) {
        $scope.markReturned = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AddReturn.EnterprisePropertyAccountId)) {
                queryService.post($scope, '/Accounts/MarkReturned', $scope.item.AddReturn).then(function (response) {
                    flash.onEvent(response);
                    if (flash.isSuccess(response)) {
                        $scope.item.AccountData.ReturnDate = $scope.item.AddReturn.ReturnDate;
                        $scope.item.AddReturn.ReturnDate = "";
                        system.utilities.closeModal('addReturn');
                    }
                });
            } else {
                var data = $scope.getCheckedAccounts();
                if ($scope.item.AddReturn === undefined) {
                    $scope.item.AddReturn = {};
                }
                $scope.item.AddReturn.Request = {
                    EnterprisePropertyAccountIds: data.EnterprisePropertyAccountIds
                };
                $scope.alert = null;

                var requestData = {
                    ReturnDate: $scope.item.AddReturn.ReturnDate,
                    EnterprisePropertyAccountIds: data.EnterprisePropertyAccountIds
                };
                dataLoadService.save($scope, requestData, '/Accounts/MarkMultipleAccountsReturned', function () {
                    system.utilities.closeModal('addReturn');
                });
            }
        };
    })
    .directive('addReturn', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/addReturn.tpl.html?' + window.impactVersion;
            },
            controller: 'addReturnCtrl'
        };
    });