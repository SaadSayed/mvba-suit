angular.module('directives.iMPACT')
    .controller('eFileConfigPartyTypeCtrl', function ($scope, flash, $timeout, eFileConfigurationService) {
        $scope.hasPartyTypeError = function (property) {
            return eFileConfigurationService.hasError(property);
        };

        $scope.resetPartyType = function (item) {
            item.Code = eFileConfigurationService.resetCode();
            $scope.savePartyType(item);
        };

        $scope.savePartyType = function (partyType) {
            if (system.utilities.isUndefinedOrNullOrEmpty(partyType.Code)) {
                partyType.Code = eFileConfigurationService.resetCode();
            }
            var data = {
                StateCourtIds: $scope.item.StateCourtIds,
                StateCourtId: $scope.item.StateCourtId,
                CountyId: $scope.item.CountyId,
                FilingType: $scope.item.FilingType,
                EFileTexasConfigurationType: $scope.eFileConfigType,
                PartyConfiguration: partyType
            };
            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/SavePartyConfiguration', function (response) {
                if (system.utilities.isSuccess(response)) {
                    partyType.Saved = true;
                    $timeout(function () {
                        partyType.Saved = false;
                    }, 5000);
                }
            });
        };
    })
    .directive('eFileConfigPartyType', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel',
                edit: '=',
                partyType: '=',
                partyTypeTitle: '=',
                eFileConfigType: '=',
                canChangeLookupData: '=canChangeLookupData'
            },
            replace: true,
            controller: 'eFileConfigPartyTypeCtrl',
            templateUrl: function () {
                return '/app/directives/partials/eFileConfigPartyType.tpl.html?' + window.impactVersion;
            }
        }
    });