angular.module('directives.iMPACT')
    .controller('taxDataCtrl', function ($rootScope, $scope, flash, queryService, dataLoadService, printService, mapper) {
        $scope.controls = {};
        $scope.edit = false;
        $scope.addTaxes = false;
        $scope.editTaxRecord = false;

        $scope.editForm = function () {
            $scope.edit = true;
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.updateTaxes = function () {
            dataLoadService.load($scope, $scope.item.Request);
        };

        $scope.inValidTaxYear = function() {
            if ($scope.item === undefined || $scope.item.Request === undefined) {
                return true;
            }
            var year = $scope.item.Request.AddTaxYear;
            if (system.utilities.isUndefinedOrNull(year)) {
                return true;
            }
            if (year.length !== 4) {
                return true;
            }
            return isNaN(year) ? true : false;
        };

        $scope.saveTaxes = function () {
            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                Items: $scope.item.TaxData.Items.filter(obj => obj.IsNotTotal)
            };
            dataLoadService.saveAndUpdate($scope, data, '/Accounts/UpdateTaxes', function() {
                $scope.addTaxes = false;
            });
        };

        $scope.addTaxData = function () {
            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                AddTaxYear: $scope.item.Request.AddTaxYear
            };
            queryService.post($scope, '/Accounts/GetAddTaxesForYearModel', data).then(function (response) {
                flash.clear();
                if (!system.utilities.isUndefinedOrNull(response.Alert) && flash.isError(response.Alert)) {
                    flash.onEvent(response.Alert);
                    $scope.addTaxes = false;
                }
                else {
                    $scope.item.TaxData.NewItems = response.NewItems;
                    $scope.addTaxes = true;
                }
            });
        };

        $scope.removeTaxRecord = function (index) {
            if (index > -1) {
                $scope.taxData.Items.splice(index, 1);
            }
        };

        $scope.cancelAddTaxData = function () {
            $scope.addTaxes = false;
            $scope.item.Request.AddTaxYear = null;
        };

        $scope.saveAddTaxData = function() {
            $scope.item.TaxData.Request = $scope.item.Request;
            var data = {
                EnterprisePropertyAccountId: $scope.Item.Request.EnterprisePropertyAccountId,
                NewItems: $scope.item.TaxData.NewItems.filter(obj => obj.IsNotTotal)
            };
            dataLoadService.saveAndUpdateWithData($scope, $scope.item.TaxData, '/Accounts/SaveNewTaxes', data, function() {
                $scope.addTaxes = false;
            });
        };

        $scope.confirmToDeleteTaxRecord = function (taxRecord) {
            if (taxRecord.IsTotal) {
                var data1 = {
                    EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId
                };

                dataLoadService.save($scope, data1, '/Accounts/DeleteAllTaxRecords', function () {
                    dataLoadService.load($scope, $scope.item.Request);
                });
            }
            else if (taxRecord.IsSubTotal) {
                var data2 = {
                    TaxYear: taxRecord.TaxYear,
                    EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId
                };

                dataLoadService.save($scope, data2, '/Accounts/DeleteTaxRecordsByYear', function () {
                    dataLoadService.load($scope, $scope.item.Request);
                });
            }
            else {
                var data3 = {
                    TaxYear: taxRecord.TaxYear,
                    SubjurisdictionKey: taxRecord.Subjurisdiction.Key,
                    EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId
                };

                dataLoadService.save($scope, data3, '/Accounts/DeleteTaxRecord', function () {
                    dataLoadService.load($scope, $scope.item.Request);
                });
            }
        };

        $scope.getDeleteTaxRecordConfirmationMessage = function(taxRecord) {
            if (taxRecord.IsSubTotal) {
                return 'Are you sure you want to delete all Tax Records for the year ' + taxRecord.TaxYear + '?';
            }
            if (taxRecord.IsTotal) {
                return 'Are you sure you want to delete all Tax Records?';
            }
            return 'Are you sure you want to delete the Tax Record?';
        };

        $scope.getDeleteTaxRecordButtonText = function(taxRecord) {
            if (taxRecord.IsSubTotal) {
                return taxRecord.TaxYear;
            }
            if (taxRecord.IsTotal) {
                return 'Delete All';
            }
            return '';
        };

        $scope.downloadWorksheet = function () {
            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                TaxCalculationYear: $scope.item.Request.TaxCalculationYear
            };

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Request.TaxCalculationMonth) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Request.TaxCalculationMonth.SelectedValue)) {
                data.TaxCalculationMonth = $scope.item.Request.TaxCalculationMonth.SelectedValue.Key;
            }
            printService.printItem($scope, '/Accounts/GenerateWorksheet', '/Accounts/DownloadWorksheet', data);
        };

        $scope.downloadDelinquentTaxStatement = function () {
            var data = {
                EnterprisePropertyAccountId: $scope.item.Request.EnterprisePropertyAccountId,
                TaxCalculationYear: $scope.item.Request.TaxCalculationYear
            };

            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Request.TaxCalculationMonth) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.Request.TaxCalculationMonth.SelectedValue)) {
                data.TaxCalculationMonth = $scope.item.Request.TaxCalculationMonth.SelectedValue.Key;
            }
            printService.printItem($scope, '/Accounts/GenerateDelinquentTaxStatement', '/Accounts/DownloadDelinquentTaxStatement', data);
        };

        $scope.showIndicatorType = function(value) {
          return !(value === 'No' || value === 'Yes');
        };

        var previousYear = 0;

        $scope.displayYear = function (taxRecord) {
            if (taxRecord.IsSubTotal || taxRecord.IsTotal) {
                return false;
            }
            var sendYear = taxRecord.TaxYear !== previousYear;
            previousYear = taxRecord.TaxYear;
            return sendYear;
        };
    })
    .directive('taxData', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/taxData.tpl.html?' + window.impactVersion;
            },
            controller: 'taxDataCtrl'
        };
    });