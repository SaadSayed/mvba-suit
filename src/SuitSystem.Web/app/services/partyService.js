angular.module('services.Directive')
    .service('partyService', ['editService', 'saveService', 'deleteService', function (editService, saveService, deleteService) {
        return {
            isNonMvbaClient: function (scope) {
                scope.showNonMvbaClientSection = system.utilities.isNotUndefinedOrNullOrEmpty(scope.item) && scope.item.MvbaClient.SelectedValue.Key === 'nonmvbaclient';
            },
            getItem: function (scope, url, title) {
                var self = this;
                editService.getItem(scope, url, title, function () {
                    self.isNonMvbaClient(scope);
                });
            },
            createParty: function (scope, url, routePart) {
                saveService.createItem(scope, url, routePart, function (response) {
                    return '/' + routePart + '/' + scope.caseId + '/' + response.Id + '/edit';
                });
            },
            updatePartyName: function (scope) {
                var self = this;
                self.isNonMvbaClient(scope);
                if (scope.showNonMvbaClientSection) {
                    scope.item.Name = scope.item.MvbaClient.SelectedValue.Value;
                }
            },
            deleteParty: function (scope, url) {
                deleteService.deleteItem(scope, url, 'suitCase/' + scope.caseId);
            }
        };
    }]);