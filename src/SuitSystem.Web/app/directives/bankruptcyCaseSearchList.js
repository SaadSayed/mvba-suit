angular.module('directives.iMPACT')
    .controller('bankruptcyCaseSearchListCtrl', function ($scope) {
        $scope.showDebtors = false;
        $scope.showClaimants = false;
    })
    .directive('bankruptcyCaseSearchList', function () {
        return {
            restrict: 'EA',
            scope: {
                record: '=record',
                loginName: '=loginName'
            },
            templateUrl: function () {
                return '/app/directives/partials/bankruptcyCaseSearchList.tpl.html?' + window.impactVersion;
            },
            controller: 'bankruptcyCaseSearchListCtrl'
        }
    });