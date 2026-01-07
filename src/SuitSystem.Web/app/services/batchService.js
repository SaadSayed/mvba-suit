angular.module('services.Directive')
    .service('batchService', ['$rootScope', 'ajax', 'flash', 'navigate', 'saveService', function ($rootScope, ajax, flash, navigate, saveService) {
        return {
            getSelectedBatchPropertyAccounts: function (scope) {
                var data = {
                    BatchId: scope.item.Id,
                    EnterprisePropertyAccountIds: [],
                    TaxCalculationMonth: scope.item.TaxCalculationMonth, // some paths may still use this
                    TaxCalculationYear: scope.item.TaxCalculationYear
                };
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.TaxCalculationMonth) &&
                    system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.TaxCalculationMonth.SelectedValue)) {
                    data.TaxCalculationMonthId = scope.item.TaxCalculationMonth.SelectedValue.Key;
                }
                scope.list.filter(function (item) {
                    if (item.Selected) {
                        data.EnterprisePropertyAccountIds.push(item.EnterprisePropertyAccountId);
                    }
                });
                return data;
            },
            refreshBatches: function (batchList) {
                var batches = batchList.Items;
                $rootScope.Batch = {
                    HasBatches: !system.utilities.isUndefinedOrNull(batches) && batches.length > 0,
                    AllBatches: batches,
                    Count: batchList.TotalCount,
                    DefaultBatchSelection: batchList.DefaultBatch,
                    AddBatch: batchList.AddBatch,
                    Batches: underscore.filter(batches, function (batch) {
                        return batch.IsDefault === false;
                    }),
                    DefaultBatch: underscore.find(batches, function (batch) {
                        return batch.IsDefault === true;
                    })
                };
                $rootScope.Batch.HasDefaultBatch = !system.utilities.isUndefinedOrNull($rootScope.Batch.DefaultBatch);
                $rootScope.Batch.HasOtherBatches = $rootScope.Batch.Batches.length > 0;
            },
            updateBatch: function (scope, url, action) {
                var self = this;
                scope.validate(scope.item.ClassName, function () {
                    var item = saveService.mapItem(scope.item);
                    ajax.post(url, item)
                        .success(function (response) {
                            scope.$broadcast('reset-tracking', scope.item);
                            if (flash.isError(response.Alert)) {
                                flash.onEvent(response.Alert);
                            } else if (system.utilities.isNotUndefinedOrNullOrEmpty(item.Id) && item.Id.toLowerCase() === response.Id) {
                                flash.onEvent(response.Alert);
                                scope.cancel();
                            } else {
                                system.utilities.isUndefinedOrNullOrEmpty(action) ? self.refreshBatches(response.BatchList) : self.refreshBatches(response);
                                var id = response.Id.toString();
                                var idx = id.indexOf('/');
                                if (idx !== -1) {
                                    id = id.substr(1 + idx);
                                }
                                var url = '/batch/' + id + '/edit';
                                flash.onRedirect(response.Alert);
                                navigate.to(url);
                            }
                        });
                });
            }
        };
    }]);