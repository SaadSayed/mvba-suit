angular.module('directives.iMPACT')
    .controller('updateCaseTaxesCtrl', function ($scope) {
        $scope.selectCase = {
            all: false
        };

        $scope.checkAllCaseTaxRecords = function () {
            angular.forEach($scope.item.Tracts, function (tract) {
                tract.all = $scope.selectCase.all;
                angular.forEach(tract.PropertyAccounts, function (propertyAccount) {
                    angular.forEach(propertyAccount.TaxRecords,
                        function (taxRecord) {
                            taxRecord.Selected = $scope.selectCase.all;
                        });
                });
                tract.SelectAll = $scope.selectCase.all;
            });
        };

        $scope.checkAllTractTaxRecords = function (tract) {
            angular.forEach(tract.PropertyAccounts, function (propertyAccount) {
                angular.forEach(propertyAccount.TaxRecords,
                    function (taxRecord) {
                        taxRecord.Selected = tract.all;
                    });
            });
            tract.SelectAll = tract.all;
        };

        $scope.$watch('selectAll', function() {
            $scope.selectCase.all = $scope.selectAll;
            $scope.checkAllCaseTaxRecords();
        });
    })
    .directive('updateCaseTaxes', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel',
                selectAll: '=?'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/updateCaseTaxes.tpl.html?' + window.impactVersion;
            },
            controller: 'updateCaseTaxesCtrl'
        }
    });