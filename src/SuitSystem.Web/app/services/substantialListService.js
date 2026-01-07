angular.module('services.Directive')
    .service('substantialListService', ['mapper', 'printService', 'queryService', 'batchService', 'flash', function (mapper, printService, queryService, batchService, flash) {
        return {
            resetReport: function (scope) {
                scope.item.DataLoadDate = '';
                scope.item.DataLoadFile = '';
                scope.item.ReturnResultsMessage = '';
                scope.item.ShowFilters = false;
                scope.item.FilterByHold.SelectedValue = {
                    Key: null,
                    Value: null
                };
                scope.item.FilterBySubjurisdiction.SelectedValue = {
                    Id: 0,
                    Value: null
                };
                scope.item.FilterByPropertyType.SelectedValue = {
                    Key: null,
                    Value: null
                };
                scope.selectAll = false;
                scope.list = [];
            },
            searchPropertyAccounts: function (scope) {
                var data = mapper.formatServerSentData(scope.item);
//                scope.$broadcast('validate-on-submit', function (isValid) {
//                    if (isValid) {
                scope.$broadcast("search", data, // see $scope.$on("search" in page.js
                    function (response) {
                            if (response.Alert !== undefined && flash.isError(response.Alert)) {
                                flash.onEvent(response.Alert);
                                return;
                            }
                            flash.clear();
                            scope.item.ShowFilters = response.ShowFilters;
                            scope.item.FilterByHold = response.FilterByHold;
                            scope.item.FilterBySubjurisdiction = response.FilterBySubjurisdiction;
                            scope.item.FilterByPropertyType = response.FilterByPropertyType;
                            scope.item.DataLoadDate = response.DataLoadDate;
                            scope.item.DataLoadFile = response.DataLoadFile;
                            scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
                            scope.$broadcast('un-check-select-all');
                        });
//                    }
//                });
            },
            broadcastSearch: function (scope) {
                var data = mapper.formatServerSentData(scope.item);
                scope.$broadcast("search", data,
                    function (response) {  // see $scope.$on("search" in page.js
                        scope.item.ShowFilters = response.ShowFilters;
                        scope.item.FilterByHold = response.FilterByHold;
                        scope.item.FilterBySubjurisdiction = response.FilterBySubjurisdiction;
                        scope.item.FilterByPropertyType = response.FilterByPropertyType;
                        scope.item.DataLoadDate = response.DataLoadDate;
                        scope.item.ReturnResultsMessage = response.ReturnResultsMessage;
                });
            },
            downloadSubstantialList: function (scope) {
                var modalId = scope.item.ReportBy === scope.item.ReportByOwner ? "setPropertyOwnerCount" : "setPropertyAccountCount";
                var data = mapper.formatServerSentData(scope.item);
                printService.downloadDocument(scope, '/SubstantialList/GenerateSubstantialList', '/SubstantialList/DownloadSubstantialList', data, function() {
                    system.utilities.closeModal(modalId);
                });
            },
            downloadAccountExport: function (scope) {
                var data = mapper.formatServerSentData(scope.item);
                printService.downloadDocument(scope, '/SubstantialList/GenerateAccountExport', '/SubstantialList/DownloadAccountExport', data, function() {
                    scope.item.EnterprisePropertyAccountIds = null;
                });
            },
            showBatchInfo: function (scope) {
                var list = scope.list;

                if (scope.item.ReportBy === 'ReportByOwner') {
                    list = underscore.flatten(underscore.pluck(scope.list, 'PropertyAccounts'));
                }

                var data = {
                    EnterprisePropertyAccountIds: underscore.pluck(list, 'EnterprisePropertyAccountId')
                };

                queryService.post(scope, '/Batches/ShowBatchInfo', data).then(function (response) {
                    angular.forEach(list, function (item) {
                        var result = underscore.find(response.BatchPropertyAccounts, function (listItem) {
                            return listItem.PropertyAccountKey === item.EnterprisePropertyAccountId;
                        });
                        if (system.utilities.isNotUndefinedOrNullOrEmpty(result)) {
                            item.Batches = result.Batches;
                        }
                    });
                });
            },
            addAccountsToBatch: function (scope, batch) {
                var data = {
                    EnterprisePropertyAccountIds: []
                };
                var list = scope.list;

                if (scope.item.ReportBy === 'ReportByOwner') {
                    list = underscore.flatten(underscore.pluck(scope.list, 'PropertyAccounts'));
                }

                list.filter(function (item) {
                    if (item.Selected) {
                        data.EnterprisePropertyAccountIds.push(item.EnterprisePropertyAccountId);
                    }
                });

                data.BatchKey = batch.Id;
                if (system.utilities.isNotUndefinedOrNullOrEmpty(scope.item.Jurisdiction.SelectedValue)) {
                    data.JurisdictionId = scope.item.Jurisdiction.SelectedValue.Id;
                }

                queryService.post(scope, '/Batches/AddToBatch', data).then(function (response) {
                    flash.onEvent(response.Alert);
                    if (!flash.isError(response.Alert)) {
                        batchService.refreshBatches(response);
                    }
                    angular.forEach(list, function (item) {
                        if (item.Selected) {
                            if (system.utilities.isUndefinedOrNullOrEmpty(item.Batches)) {
                                item.Batches = [];
                            }
                            var foundItem = underscore.find(item.Batches, function (batchName) {
                                return batchName === batch.Name;
                            });
                            if (foundItem === undefined) {
                                item.Batches.push(batch.Name);
                            }
                        }
                    });
                });
            },
            cancelDownload: function (scope) {
              printService.cancelDownload();
              system.utilities.resetProcessing(scope);
            },
            clearResults: function (scope) {
                scope.list = [];
                scope.item.ShowFilters = false;
                scope.item.ReturnResultsMessage = '';
                scope.item.DataLoadDate = '';
                scope.item.PropertyAccountCount = 1000;
                scope.item.PropertyOwnerCount = 200;
            }
        };
    }]);