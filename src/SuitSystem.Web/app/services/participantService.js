angular.module('services.Directive')
    .service('participantService', ['queryService', function (queryService) {
        return {
            onParticipantChange: function (scope) {
                scope.item.Rules.IsDebtor = scope.item.ParticipantType.SelectedValue.Key === 'Debtor' || scope.item.ParticipantType.SelectedValue.Key === 'debtor';
                scope.item.Rules.IsCustom = scope.item.ParticipantType.SelectedValue.Key === 'Custom' || scope.item.ParticipantType.SelectedValue.Key === 'custom';
                scope.item.Rules.IsTrustee = scope.item.ParticipantType.SelectedValue.Key === 'Trustee' || scope.item.ParticipantType.SelectedValue.Key === 'U.S. Trustee' || scope.item.ParticipantType.SelectedValue.Key === 'trustee' || scope.item.ParticipantType.SelectedValue.Key === 'ustrustee';
            },
            onCommonTrusteeChange: function (scope) {
                if (scope.item !== undefined) {
                    var id = scope.item.CommonBankruptcyTrustee.SelectedValue.Id;
                    queryService.get(scope, '/CommonBankruptcyTrustees/Get/' + id).then(function (response) {
                        scope.item.Name = response.Item.Name;
                        scope.item.Email = response.Item.Email;
                        scope.item.Phone = response.Item.Phone;
                        scope.item.Fax = response.Item.Fax;
                        scope.item.Address.CareOf = response.Item.Address.CareOf;
                        scope.item.Address.Street = response.Item.Address.Street;
                        scope.item.Address.City = response.Item.Address.City;
                        scope.item.Address.ZipCode = response.Item.Address.ZipCode;
                        scope.item.Address.ZipPlus = response.Item.Address.ZipPlus;
                        var state = scope.item.Address.State.Values.find(item => item.Key === response.Item.Address.State.Key);
                        scope.item.Address.State.SelectedValue = state;
                    });
                }
            }
        };
    }]);