angular.module('directives.iMPACT')
    .controller('eFileConfigPartyTypesCtrl', function ($scope, flash, $timeout, eFileConfigurationService, populateService, queryService) {
        eFileConfigurationService.hasDefaultSettings($scope);

        $scope.editForm = function () {
            if ($scope.item.ConfigChange) {
                eFileConfigurationService.displayUnsavedConfigError();
                return;
            }
            $scope.edit = true;
            $scope.populateSuitPartyTypes();
        };

        $scope.$watch('item.ConfigChange', function() {
            if ($scope.item != undefined && $scope.item.ConfigChange) {
                $scope.edit = false;
            }
        });

        $scope.deletePartyTypes = function() {
            var data = {
                StateCourtIds: $scope.item.StateCourtIds,
                StateCourtId: $scope.item.StateCourtId,
                CountyId: $scope.item.CountyId,
                FilingType: $scope.item.FilingType,
                EFileTexasConfigurationType: $scope.eFileConfigType
            };
            queryService.post2($scope, '/EFilingConfigurations/DeletePartyConfigurations', data, function() {
                $scope.populateSuitPartyTypes();
                $scope.populateTaxWarrantPartyTypes();
            });
        };

        $scope.populateSuitPartyTypes = function() {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.CaseTypes.SuitCode.Code)) {
                return;
            }
            var data = eFileConfigurationService.getCaseTypeCodeChangeData($scope.item, $scope.item.CaseTypes.SuitCode.Code.Key, 'suitcasetype');
            populateService.populate($scope, '/EFileTexasCodes/GetPartyTypes/', data, function (response) {
                $scope.item.SuitPartyType = response;

                //call tax warrant party types after suit party types are populated
                $scope.populateTaxWarrantPartyTypes();
            });
        };

        $scope.populateTaxWarrantPartyTypes = function() {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.CaseTypes.TaxWarrantCode.Code)) {
                return;
            }
            var data = eFileConfigurationService.getCaseTypeCodeChangeData($scope.item, $scope.item.CaseTypes.TaxWarrantCode.Code.Key, 'taxwarrantcasetype');
            populateService.populate($scope, '/EFileTexasCodes/GetPartyTypes/', data, function (response) {
                $scope.item.TaxWarrantPartyType = response;
            });
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.pasteForm = function () {
            var data = {
                CountyId: $scope.item.CountyId,
                StateCourtIds: $scope.item.StateCourtIds,
                FilingType: $scope.item.FilingType,
                ConfigureCourts: $scope.item.ConfigureCourts
            };
            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/PastePartyConfigurations', function (response) {
                $scope.item.SuitPartyType = response.SuitPartyType;
                $scope.item.TaxWarrantPartyType = response.TaxWarrantPartyType;
                flash.onEvent(response.Alert);
            });
        };

        $scope.copyForm = function () {
            var data = {
                CountyId: $scope.item.CountyId,
                StateCourtIds: $scope.item.StateCourtIds,
                FilingType: $scope.item.FilingType
            };
            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/CopyEFilingConfiguration', function() {
                eFileConfigurationService.hasDefaultSettings($scope);
            });
        };
    })
    .directive('eFileConfigPartyTypes', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel',
                edit: '=',
                canChangeLookupData: '=canChangeLookupData'
            },
            replace: true,
            controller: 'eFileConfigPartyTypesCtrl',
            templateUrl: function () {
                return '/app/directives/partials/eFileConfigPartyTypes.tpl.html?' + window.impactVersion;
            }
        }
    });