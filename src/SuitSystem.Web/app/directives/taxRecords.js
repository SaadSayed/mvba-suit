angular.module('directives.iMPACT')
    .controller('taxRecordsCtrl', function ($rootScope, $scope, flash, navigate, ajax, queryService) {
        $scope.edit = false;
        $scope.addTaxes = false;

        $scope.editForm = function () {
            $scope.edit = true;
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.updateTotals = function(condition, response) {
            var item = underscore.find($scope.item.TaxRecords, condition);
            item.BaseTax = response.BaseTax;
            item.MaintenanceOperationsTax = response.MaintenanceOperationsTax;
            item.InterestSinkingTax = response.InterestSinkingTax;
            item.IsEstimate = response.IsEstimate;
            item.PenaltyDue = response.PenaltyDue;
            item.InterestDue = response.InterestDue;
            item.FeeDue = response.FeeDue;
            item.TotalDue = response.TotalDue;
        };

        $scope.calculateTotalDue = function (taxRecord) {
            var data = {
                TaxRecordId: taxRecord.Id,
                BaseTax: taxRecord.BaseTax,
                TaxCalculationMonth: $scope.item.TaxCalculationMonth.SelectedValue.Key,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };
            var url = $scope.entityType === 'bankruptcy' ? '/BankruptcyPropertyAccount/CalculateTotalDue' : '/TractPropertyAccount/CalculateTotalDue';

            queryService.post2($scope, url, data, function(response) {
                $scope.updateTotals(function(item) {
                    return item.Id === taxRecord.Id;
                }, response.TaxRecord);

                $scope.updateTotals(function(item) {
                    return item.IsSubTotal && item.TaxYear === taxRecord.TaxYear;
                }, response.SubTotal);

                $scope.updateTotals(function(item) {
                    return item.IsTotal;
                }, response.Total);
            });
        };

        $scope.calculateTaxes = function () {
            var data = {
                PropertyAccountId: $scope.item.Id,
                TaxCalculationMonth: $scope.item.TaxCalculationMonth.SelectedValue.Key,
                TaxCalculationYear: $scope.item.TaxCalculationYear
            };
            var url = $scope.entityType === 'bankruptcy' ? '/BankruptcyPropertyAccount/CalculateTaxes' : '/TractPropertyAccount/CalculateTaxes';

            queryService.post2($scope, url, data, function(response) {
                flash.onEvent(response.Alert);
                $scope.item.TaxRecords = response.TaxRecords;
            });
        };

        $scope.inValidTaxYear = function() {
            if ($scope.item === undefined || $scope.item.Request === undefined) {
                return true;
            }
            var year = $scope.item.Request.TaxYear;
            return system.utilities.isInValidYear(year);
        };

        $scope.addTaxRecords = function () {
            var url = $scope.entityType === 'bankruptcy' ? '/BankruptcyPropertyAccount/AddTaxRecords' : '/TractPropertyAccount/AddTaxRecords';

            queryService.post($scope, url, $scope.item.Request).then(function (response) {
                flash.clear();
                if (!system.utilities.isUndefinedOrNull(response.Alert) && flash.isError(response.Alert)) {
                    flash.onEvent(response.Alert);
                    $scope.addTaxes = false;
                }
                else {
                    $scope.item.AddTaxRecords = response.TaxRecords;
                    $scope.addTaxes = true;
                }
            });
        };

        $scope.cancelAddTaxRecords = function () {
            $scope.addTaxes = false;
            $scope.item.Request.TaxYear = null;
        };

        $scope.confirmToDeleteTaxRecord = function (taxRecord) {
            var url = $scope.entityType === 'bankruptcy' ? 'Bankruptcy' : 'Tract';

            if (taxRecord.IsSubTotal) {
                $scope.deleteTaxRecord(taxRecord, '/'+ url + 'PropertyAccount/DeleteForTaxYear');
            }
            else if (taxRecord.IsTotal) {
                $scope.deleteTaxRecord(taxRecord, '/'+ url + 'PropertyAccount/DeleteAll');
            }
            else {
                $scope.deleteTaxRecord(taxRecord, '/'+ url + 'PropertyAccount/DeleteTaxRecord');
            }
        };

        $scope.deleteTaxRecord = function (taxRecord, url) {
            var data = {
                TaxRecordId: taxRecord.Id,
                PropertyAccountId: $scope.item.Id,
                TaxYear: taxRecord.TaxYear
            };
            ajax.post(url, data)
                .success(function (response) {
                    if (flash.isError(response)) {
                        flash.onEvent(response);
                    } else if (flash.isSuccess(response)) {
                        var alert = response;
                        var url = $scope.entityType === 'bankruptcy' ? 'Bankruptcy' : 'Tract';
                        ajax.get('/'+ url +'PropertyAccount/Edit/'+$scope.item.Id)
                            .success(function (response) {
                                $scope.item = response;
                                if (response.TaxRecords.length === 0) {
                                    $scope.edit = false;
                                }
                                flash.onEvent(alert);
                            });
                    }
                });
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
    })
    .directive('taxRecords', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel',
                entityType: '=?'
            },
            replace: true,
            templateUrl: function () {
                return '/app/directives/partials/taxRecords.tpl.html?' + window.impactVersion;
            },
            controller: 'taxRecordsCtrl',
            link: function (scope) {
                if (system.utilities.isUndefinedOrNullOrEmpty(scope.entityType)) {
                    scope.entityType = 'tract';
                }
            }
        };
    });