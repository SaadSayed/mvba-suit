angular.module('services.Directive')
    .service('dataLoadService', ['flash', 'queryService', '$filter', 'mapper', 'navigate', function (flash, queryService, $filter, mapper, navigate) {
        return {
            save: function (scope, item, url, onSuccess, onFailure) {
                var data = mapper.formatServerSentData(item);
                queryService.post(scope, url, data).then(function (response) {
                    flash.onEvent(response);
                    if (flash.isSuccess(response)) {
                        onSuccess();
                    } else {
                        if (onFailure !== undefined) {
                            onFailure();
                        }
                    }
                });
            },
            saveAndUpdate: function (scope, item, url, onSuccess) {
                var data = mapper.formatServerSentData(item);
                var self = this;
                queryService.post(scope, url, data).then(function (response) {
                    if (flash.isSuccess(response)) {
                        self.load(scope, item.Request, response, onSuccess);
                    }
                    else {
                        flash.onEvent(response);
                    }
                });
            },
            saveAndUpdateWithData: function (scope, item, url, data, onSuccess) {
                var self = this;
                queryService.post(scope, url, data).then(function (response) {
                    if (flash.isSuccess(response)) {
                        self.load(scope, item.Request, response, onSuccess);
                    }
                    else {
                        flash.onEvent(response);
                    }
                });
            },
            displayTaxYear: function(scope) {
                var previousYear = 0;
                angular.forEach(scope.item.TaxData.Items, function(taxRecord) {
                    if (taxRecord.IsSubTotal || taxRecord.IsTotal) {
                        taxRecord.DisplayTaxYear = false;
                    }
                    else {
                        taxRecord.DisplayTaxYear = taxRecord.TaxYear !== previousYear;
                        previousYear = taxRecord.TaxYear;
                    }
                });
            },
            load: function (scope, data, alert, onSuccess) {
                var self = this;
                var requestData = {
                    EnterprisePropertyAccountId: data.EnterprisePropertyAccountId,
                    TaxCalculationMonth: undefined,
                    TaxCalculationYear: data.TaxCalculationYear
                };
                if (system.utilities.isNotUndefinedOrNullOrEmpty(data.TaxCalculationMonth) && system.utilities.isNotUndefinedOrNullOrEmpty(data.TaxCalculationMonth.SelectedValue)) {
                    requestData.TaxCalculationMonth = data.TaxCalculationMonth.SelectedValue.Key;
                }
                queryService.post(scope, '/Accounts/Details', requestData).then(function (response) {
                    scope.item = response;
                    self.displayTaxYear(scope);
                    if (response.Alert !== undefined) {
                        if (response.EnterprisePropertyAccountId === "") {
                            flash.onRedirect(response.Alert);
                            navigate.to('/viewAccounts/');
                        } else {
                            flash.onEvent(response.Alert);
                        }
                    }
                    if (alert !== undefined) {
                        flash.onEvent(alert);
                    }
                    if (onSuccess !== undefined) {
                        onSuccess();
                    }
                });
            },
            verifyDate: function(scope, value) {
                var result = {
                    IsValidDate: true,
                    Message: ""
                };
                if (new Date(value).getTime() < new Date(1939, 1, 1).getTime()) {
                    result.Message = "Date cannot be before 1/1/1939";
                    result.IsValidDate = false;
                    return result;
                }

                if (new Date(value).getTime() > new Date(system.utilities.getCurrentDate()).getTime()) {
                    result.Message = "Date cannot be in future";
                    result.IsValidDate = false;
                    return result;
                }

                if (system.utilities.getDiffFromCurrentDate(value) > 30) {
                    result.Message = "Date is more than 30 days old";
                }
                return result;
            }
        };
    }]);