angular.module('directives.iMPACT')
    .controller('propertyAccountsOfTractCtrl', function ($scope, flash, navigate) {
        $scope.getAccounts = function() {
            return $scope.inactive ? $scope.model.InactivePropertyAccounts : $scope.model.PropertyAccounts;
        };

        $scope.hasAccounts = function() {
            return $scope.inactive ? $scope.model.InactivePropertyAccounts.length > 0 : $scope.model.PropertyAccounts.length > 0;
        };

        $scope.addNewPropertyAccount = function() {
            if ($scope.model.HasJudgment) {
                flash.onEvent($scope.model.NoNewPropertyAccountAlert);
            } else {
                navigate.to('tractPropertyAccount/' + $scope.model.CaseId + '/' + $scope.model.Id + '/new');
            }
        };
    })
    .directive('propertyAccountsOfTract', function () {
        return {
            restrict: 'EA',
            scope: {
                model: '=ngModel',
                inactive: '=inactive',
                isBankruptcy: '=isBankruptcy'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/propertyAccountsOfTract.tpl.html?' + window.impactVersion;
            },
            controller: 'propertyAccountsOfTractCtrl'
        }
    });