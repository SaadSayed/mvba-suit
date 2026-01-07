angular.module('directives.iMPACT')
    .controller('accountDataCtrl', function ($scope, dataLoadService, queryService, flash) {
        $scope.controls = {};
        $scope.edit = false;
        $scope.editForm = function () {
            $scope.edit = true;
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.save = function () {
            $scope.item.AccountData.Request = $scope.item.Request;

            // per discussion w/Weston, don't let user change AccountNumber 
			// Account number should only be changed through dataload related change.

            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                AssessedName: $scope.item.AccountData.AssessedName,
                OwnerAddress: $scope.item.AccountData.OwnerAddress,
                GeoNumber: $scope.item.AccountData.GeoNumber,
                LegalDescription: $scope.item.AccountData.LegalDescription
            };

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AccountData.PropertyType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AccountData.PropertyType.SelectedValue)) {
                data.PropertyType = $scope.item.AccountData.PropertyType.SelectedValue.Key;
            }
            dataLoadService.save($scope, data, '/Accounts/UpdateAccountData', function () {
                dataLoadService.load($scope, $scope.item.Request);
            });
        };
    })
    .directive('accountData', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel'
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/accountData.tpl.html?' + window.impactVersion;
            },
            controller: 'accountDataCtrl'
        };
    });
