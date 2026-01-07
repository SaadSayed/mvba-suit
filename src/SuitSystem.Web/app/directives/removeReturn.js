angular.module('directives.iMPACT')
    .controller('removeReturnCtrl', function ($scope, queryService, dataLoadService, flash) {
        $scope.removeMultipleReturnDates = function () {
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.EnterprisePropertyAccountId)) {
                var data2 = {
                    EnterprisePropertyAccountId: $scope.item.EnterprisePropertyAccountId
                };
                queryService.post($scope, '/Accounts/RemoveReturnDate', data2)
                    .then(function (response) {
                        flash.onEvent(response);
                        if (flash.isSuccess(response)) {
                            $scope.item.AccountData.ReturnDate = "";
                            $scope.item.AddReturn.ReturnDate = "";
                            system.utilities.closeModal('removeMultipleReturnDates');
                        }
                    });
            } else {
                var data = $scope.getCheckedAccounts();
                if ($scope.item.AddReturn === undefined) {
                    $scope.item.AddReturn = {};
                }
                // we're just using the same object for the data it contains
                $scope.item.AddReturn.Request = {
                    EnterprisePropertyAccountIds: data.EnterprisePropertyAccountIds
                };
                $scope.alert = null;
                var closeModal = function () {
                    system.utilities.closeModal('removeMultipleReturnDates');
                };
                dataLoadService.save($scope, $scope.item.AddReturn, '/Accounts/RemoveMultipleReturnDates', closeModal, closeModal);
            }
        };
    })
    .directive('removeReturn', function () {
        return {
            restrict: 'EA',
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/removeReturn.tpl.html?' + window.impactVersion;
            },
            controller: 'removeReturnCtrl'
        };
    });