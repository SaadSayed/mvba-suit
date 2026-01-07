angular.module('directives.iMPACT')
    .controller('legalStatusCtrl', function ($scope, dataLoadService) {
        $scope.controls = {};
        $scope.edit = false;
        $scope.editForm = function () {
            $scope.edit = true;
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.clearAlert = function () {
            $scope.alert = null;
        };

        $scope.save = function () {
            $scope.item.LegalStatus.Request = $scope.item.Request;
            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                SuitCauseNumber: $scope.item.LegalStatus.SuitCauseNumber,
                JudgmentDate: $scope.item.LegalStatus.JudgmentDate,
                BankruptcyCaseNumber: $scope.item.LegalStatus.BankruptcyCaseNumber,
                SitusAddress: $scope.item.LegalStatus.SitusAddress,
                AssignedHolds: $scope.item.LegalStatus.PropertyAccountHoldList.AssignedHolds
            };

            dataLoadService.save($scope, data, '/Accounts/UpdateLegalStatusInfo', function () {
                dataLoadService.load($scope, $scope.item.Request);
            });
        };

        $scope.deleteHold = function (hold) {
            data = {
                HoldKey: hold.HoldKey,
                ApplyToAllAccountsForThisOwner: hold.ApplyToAllAccountsForThisOwner,
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId
            };
            return dataLoadService.save($scope, data, '/Accounts/DeleteHold', function () {
                dataLoadService.load($scope, $scope.item.Request);
            });
        };
    })
    .directive('legalStatus', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/legalStatus.tpl.html?' + window.impactVersion;
            },
            controller: 'legalStatusCtrl'
        };
    });