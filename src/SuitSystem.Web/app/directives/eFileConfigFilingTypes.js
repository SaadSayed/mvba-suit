angular.module('directives.iMPACT')
    .controller('eFileConfigFilingTypesCtrl', function ($scope, flash, $timeout, populateService, eFileConfigurationService, queryService) {

        eFileConfigurationService.hasDefaultSettings($scope);

        $scope.editForm = function () {
            if ($scope.item.ConfigChange) {
                eFileConfigurationService.displayUnsavedConfigError();
                return;
            }
            $scope.edit = true;
            $scope.populateSuitFilingCodes();
        };

        $scope.$watch('item.ConfigChange', function() {
            if ($scope.item != undefined && $scope.item.ConfigChange) {
                $scope.edit = false;
            }
        });

        $scope.deleteFilingTypes = function() {
            var data = {
                StateCourtIds: $scope.item.StateCourtIds,
                StateCourtId: $scope.item.StateCourtId,
                CountyId: $scope.item.CountyId,
                FilingType: $scope.item.FilingType,
                EFileTexasConfigurationType: $scope.eFileConfigType
            };
            queryService.post2($scope, '/EFilingConfigurations/DeleteFilingCodeConfigurations', data, function() {
                $scope.populateSuitFilingCodes();
                $scope.populateTaxWarrantFilingCodes();
            });
        };

        $scope.populateSuitFilingCodes = function () {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.CaseTypes.SuitCode.Code)) {
                return;
            }
            var data = eFileConfigurationService.getCaseTypeCodeChangeData($scope.item, $scope.item.CaseTypes.SuitCode.Code.Key, 'suitcasetype');
            populateService.populate($scope, '/EFileTexasCodes/GetFilingCodes/', data, function (response) {
                $scope.item.SuitFilingType = response;

                //call tax warrant filing codes after suit filing codes are populated
                $scope.populateTaxWarrantFilingCodes();
            });
        };

        $scope.populateTaxWarrantFilingCodes = function () {
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.CaseTypes.TaxWarrantCode.Code)) {
                return;
            }
            var data = eFileConfigurationService.getCaseTypeCodeChangeData($scope.item, $scope.item.CaseTypes.TaxWarrantCode.Code.Key, 'taxwarrantcasetype');
            populateService.populate($scope, '/EFileTexasCodes/GetFilingCodes/', data, function (response) {
                $scope.item.TaxWarrantFilingType = response;
            });
        };

        $scope.populateDocumentTypes = function() {
            if (system.utilities.isUndefinedOrNullOrEmpty(filingCode.Code)) {
                return;
            }
            var data = {
                StateCourtId: $scope.item.StateCourtId,
                CountyId: $scope.item.CountyId,
                CourtCode: $scope.item.CourtCode.Code.Key,
                FilingCode: filingCode.Code.Key,
                FilingType: $scope.item.FilingType,
                CodeId: filingCode.CodeId
            };

            populateService.populate($scope, '/EFileTexasCodes/GetDocumentTypes/', data, function (response) {
                filingCode.DocumentType = response;
                if (!system.utilities.isUndefinedOrNull(response.Code) && system.utilities.isNotUndefinedOrNullOrEmpty(response.Code.Key)) {
                    $scope.saveFilingType(filingCode);
                }
            });

            if (filingCode.Code === null) {
                $scope.resetFilingType(filingCode);
            }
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
            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/PasteFilingCodeConfigurations', function (response) {
                $scope.item.SuitFilingType = response.SuitFilingType;
                $scope.item.TaxWarrantFilingType = response.TaxWarrantFilingType;
                flash.onEvent(response.Alert);
            });
        };

        $scope.copyForm = function () {
            var data = {
                CountyId: $scope.item.CountyId,
                StateCourtIds: $scope.item.StateCourtIds,
                FilingType: $scope.item.FilingType
            };
            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/CopyEFilingConfiguration', function () {
                eFileConfigurationService.hasDefaultSettings($scope);
            });
        };
    })
    .directive('eFileConfigFilingTypes', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel',
                edit: '=',
                canChangeLookupData: '='
            },
            replace: true,
            controller: 'eFileConfigFilingTypesCtrl',
            templateUrl: function () {
                return '/app/directives/partials/eFileConfigFilingTypes.tpl.html?' + window.impactVersion;
            }
        }
    });