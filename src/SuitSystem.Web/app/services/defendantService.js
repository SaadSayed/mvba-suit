angular.module('services.Directive')
    .service('defendantService', ['queryService', function (queryService) {
        return {
            onDefendantTypeChange: function (scope) {
                var self = this;
                if (scope.item !== undefined) {
                    var key = scope.item.DefendantType.SelectedValue.Key;
                    scope.item.Rules.IsIndividual = key === 'individual';
                    scope.item.Rules.IsFederalGovernment = key === 'federal';
                    scope.item.Rules.HasCorporateInformation = !scope.item.Rules.IsIndividual && !scope.item.Rules.IsFederalGovernment && key !== 'genericbusiness' && key !== 'stateoftexas';
                    if (scope.item.Rules.IsIndividual) {
                        self.splitDefendantName(scope.item, scope.item.DefendantType);
                    }
                }
            },
            onCapacityChange: function (scope) {
                if (scope.item !== undefined) {
                    var key = scope.item.Capacity.SelectedValue.Key;
                    scope.item.Rules.IsLienholder = key === 'lienholder' || key === 'judgmentlienholder';
                }
            },
            onServiceTypeChange: function (scope) {
                if (scope.item !== undefined) {
                    var key = scope.item.ServiceType.SelectedValue.Key;
                    scope.item.Rules.IsSecretaryOfState = key === 'secretary';
                }
            },
            onCommonServicePartyChange: function (scope) {
                if (scope.item !== undefined) {
                    var id = scope.item.CommonServiceParty.SelectedValue.Id;
                    queryService.get(scope, '/CommonDefendants/GetCommonServicePartyInfo/'+ id).then(function (response) {
                        scope.item.ServiceParty = response.ServiceParty;
                        scope.item.ServicePartyType.SelectedValue = response.ServicePartyType;
                        scope.item.ServiceAddress = response.ServiceAddress;
                    });
                }
            },
            onCommonDefendantChange: function (scope) {
                if (scope.item !== undefined) {
                    var id = scope.item.CommonDefendant.SelectedValue.Id;
                    var data = {
                        CommonDefendantId: scope.item.CommonDefendant.SelectedValue.Id,
                        DefendantId: scope.item.Id,
                        CaseId: scope.item.CaseId,
                        DisplayOrderNumber: scope.item.DisplayOrderNumber
                    };
                    queryService.post(scope, '/Defendants/PopulateCommonDefendant', data).then(function (response) {
                        scope.item = response;
                        scope.onDefendantTypeChange();
                    });
                }
            },
            splitDefendantName: function (item, typeDdl) {
                if (system.utilities.isNotUndefinedOrNullOrEmpty(typeDdl) && system.utilities.isNotUndefinedOrNullOrEmpty(typeDdl.SelectedValue) && typeDdl.SelectedValue.Key !== 'individual' || item.Name === null || item.Name.length === 0) {
                    return;
                }
                queryService.post(item.Name, '/Defendants/ParseDefendantName', {
                    Name: item.Name
                }).then(function (response) {
                    item.GivenName = response.GivenName;
                    item.MiddleName = response.MiddleName;
                    item.Surname = response.Surname;
                    item.NameSuffix = response.Suffix;
                });
            },
            isLastNameBlank: function(item, typeDdl) {
                if (item === undefined) {
                    return false;
                }
                return typeDdl.SelectedValue.Key === 'individual' && system.utilities.isUndefinedOrNullOrEmpty(item.Surname);
            }
        };
    }]);