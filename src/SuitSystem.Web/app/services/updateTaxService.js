angular.module('services.Directive')
    .service('updateTaxService', ['saveService', function (saveService) {
        return {
            updateCaseTaxes: function (scope, caseId, tracts) {
                var data = {
                    Id: caseId,
                    ItemIds: []

                };
                angular.forEach(tracts, function (tract) {
                    angular.forEach(tract.PropertyAccounts, function (propertyAccount) {
                        angular.forEach(propertyAccount.TaxRecords,
                            function (taxRecord) {
                                if (taxRecord.Selected) {
                                    data.ItemIds.push(taxRecord.Id);
                                }
                            });
                    });
                });
                saveService.updateItemWithDataAndReload(scope, '/Case/UpdateTaxes/', data);
            },
            updateWorkingSetTaxes: function (scope) {
                var data = {
                    Cases: []
                };
                scope.item.Cases.filter(function (item) {
                    if (item.CanUpdateTaxes) {
                        var caseItem = {
                            Id: item.CaseId,
                            ItemIds: []
                        };
                        angular.forEach(item.Tracts, function (tract) {
                            angular.forEach(tract.PropertyAccounts, function (propertyAccount) {
                                angular.forEach(propertyAccount.TaxRecords,
                                    function (taxRecord) {
                                        if (taxRecord.Selected) {
                                            caseItem.ItemIds.push(taxRecord.Id);
                                        }
                                    });
                            });
                        });
                        if (caseItem.ItemIds.length > 0) {
                            data.Cases.push(caseItem);
                        }
                    }
                });
                saveService.updateItemWithDataAndReload(scope, '/WorkingSets/UpdateTaxes/', data);
            }
        };
    }]);