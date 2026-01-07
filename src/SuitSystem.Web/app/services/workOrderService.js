angular.module('services.Directive')
    .service('workOrderService', ['queryService', function (queryService) {
        return {
            updateSubjurisdictions: function (scope) {
                queryService.get(scope, "/dropDownList/GetActiveClientSubjurisdictionsForWorkOrderJurisdictionMultiSelect/" + scope.item.Jurisdiction.SelectedValue.Id).then(function (response) {
                    scope.item.Subjurisdictions = response;
                });
            },
            updateJurisdictionInfo: function (scope) {
                var self = this;
                if (!scope.item.Jurisdiction.SelectedValue) {
                    return;
                }
                queryService.get(scope, "/workOrders/GetMassMailInfoForJurisdiction/" + scope.item.Jurisdiction.SelectedValue.Id).then(function (response) {
                    scope.item.Id = response.Id;
                    scope.item.Dataload = response.Dataload;
                    scope.item.ReturnAddress = response.ReturnAddress;
                    scope.item.LetterheadAddress = response.LetterheadAddress;
                    scope.item.LetterPhone = response.LetterPhone;
                    scope.item.Instructions = response.Instructions;
                    scope.item.CutoffDate = response.CutoffDate;
                    scope.item.DeadlineDate = response.DeadlineDate;

                    self.updateSubjurisdictions(scope);
                });
            }
        };
    }]);