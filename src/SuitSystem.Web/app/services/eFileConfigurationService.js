angular.module('services.Directive')
    .service('eFileConfigurationService', ['ajax', 'flash', 'queryService', function (ajax, flash, queryService) {
        return {
            resetCode: function () {
                return {
                    Key: null,
                    Value: null
                };
            },
            clearOnCaseCategoryCodeChange: function (item) {
                var self = this;
                if (!system.utilities.isUndefinedOrNullOrEmpty(item.CaseTypes)) {
                    item.CaseTypes.SuitCode.Code = self.resetCode();
                    item.CaseTypes.TaxWarrantCode.Code = self.resetCode();
                    item.CaseTypes.Values = [];
                }
                if (!system.utilities.isUndefinedOrNullOrEmpty(item.RemedyType)) {
                    item.RemedyType.Code = self.resetCode();
                    item.RemedyType.Values = [];
                }
                if (!system.utilities.isUndefinedOrNullOrEmpty(item.DamageAmountType)) {
                    for (var i = 0; i < item.DamageAmountType.Codes.length; i++) {
                        item.DamageAmountType.Codes[i].Code = self.resetCode();
                    }
                    item.DamageAmountType.Values = [];
                }
                self.clearOnSuitCaseTypeCodeChange(item);
                self.clearOnTaxWarrantCaseTypeCodeChange(item);
            },
            clearOnCourtCodeChange: function (item) {
                var self = this;
                if (!system.utilities.isUndefinedOrNullOrEmpty(item.FilerType)) {
                    item.FilerType.Code = self.resetCode();
                    item.FilerType.Values = [];
                }
                if (!system.utilities.isUndefinedOrNullOrEmpty(item.CaseCategory)) {
                    item.CaseCategory.Code = self.resetCode();
                    item.CaseCategory.Values = [];
                }
                self.clearOnCaseCategoryCodeChange(item);
            },
            clearOnSuitCaseTypeCodeChange: function (item) {
                var self = this;
                item.SuitPartyType.Values = [];
                item.SuitFilingType.Values = [];
                var i;
                for (i = 0; i < item.SuitPartyType.Codes.length; i++) {
                    item.SuitPartyType.Codes[i].Code = self.resetCode();
                }
                for (i = 0; i < item.SuitFilingType.Codes.length; i++) {
                    item.SuitFilingType.Codes[i].Code = self.resetCode();
                    self.clearOnFilingTypeCodeChange(item.SuitFilingType.Codes[i]);
                }
            },
            clearOnTaxWarrantCaseTypeCodeChange: function (item) {
                var self = this;
                item.TaxWarrantPartyType.Values = [];
                item.TaxWarrantFilingType.Values = [];
                var i;
                for (i = 0; i < item.TaxWarrantPartyType.Codes.length; i++) {
                    item.TaxWarrantPartyType.Codes[i].Code = self.resetCode();
                }
                for (i = 0; i < item.TaxWarrantFilingType.Codes.length; i++) {
                    item.TaxWarrantFilingType.Codes[i].Code = self.resetCode();
                    self.clearOnFilingTypeCodeChange(item.TaxWarrantFilingType.Codes[i]);
                }
            },
            clearOnFilingTypeCodeChange: function (item) {
                var self = this;
                if (!system.utilities.isUndefinedOrNullOrEmpty(item.DocumentType)) {
                    item.DocumentType.Values = [];
                    item.DocumentType.Code = self.resetCode();
                }
            },
            hasError: function (property) {
                return !system.utilities.isUndefinedOrNull(property) && !system.utilities.isUndefinedOrNull(property.Alert) && property.Alert.Type === 'danger';
            },
            updateConfiguration: function (scope, data, updateUrl, onSuccess) {
                ajax.post(updateUrl, data).success(function (response) {
                    if (!system.utilities.isUndefinedOrNullOrEmpty(onSuccess)) {
                        onSuccess(response);
                    }
                    else {
                        flash.onEvent(response.Alert);
                    }
                });
            },
            hasDefaultSettings: function (scope) {
                queryService.get(scope, '/EFileTexasSettings/HasDefaultSettings/').then(function (response) {
                    scope.hasDefaultSettings = response;
                });
            },
            getCaseTypeCodeChangeData: function (item, caseType, configurationType) {
                return {
                    StateCourtId: item.StateCourtId,
                    CountyId: item.CountyId,
                    CourtCode: item.CourtCode.Code.Key,
                    CaseCategoryCode: item.CaseCategory.Code.Key,
                    CaseTypeCode: caseType,
                    EFileTexasConfigurationType: configurationType,
                    FilingType: item.FilingType
                };
            },
            displayUnsavedConfigError: function () {
                flash.onEvent({
                    Type: 'danger',
                    Text: 'Case Configuration has unsaved changes, please save the changes or refresh the page to edit this section'
                });
            }
        };
    }]);