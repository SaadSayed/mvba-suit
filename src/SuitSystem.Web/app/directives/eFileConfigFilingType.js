angular.module('directives.iMPACT')
    .controller('eFileConfigFilingTypeCtrl', function ($scope, flash, $timeout, populateService, eFileConfigurationService) {

        $scope.populateOnFilingCodeChange = function (filingCode) {
            eFileConfigurationService.clearOnFilingTypeCodeChange(filingCode);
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

        $scope.hasFilingTypeError = function (property) {
            return eFileConfigurationService.hasError(property);
        };

        $scope.getFilingType = function (filingCode, documentType) {
            return system.utilities.isUndefinedOrNullOrEmpty(documentType) ? filingCode : filingCode + ' (' + documentType + ')';
        };

        $scope.resetFilingType = function (filingCode) {
            var data = {
                StateCourtIds: $scope.item.StateCourtIds,
                StateCourtId: $scope.item.StateCourtId,
                CountyId: $scope.item.CountyId,
                FilingType: $scope.item.FilingType,
                EFileTexasConfigurationType: $scope.eFileConfigType,
                FilingCodeConfiguration: filingCode
            };

            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/ClearFilingCodeConfiguration', function (response) {
                if (system.utilities.isSuccess(response)) {
                    filingCode.Code = eFileConfigurationService.resetCode();
                    eFileConfigurationService.clearOnFilingTypeCodeChange(filingCode);
                    filingCode.Saved = true;
                    $timeout(function () {
                        filingCode.Saved = false;
                    }, 5000);
                }
            });
        };

        $scope.resetDocumentType = function (item) {
            item.DocumentType.Code = eFileConfigurationService.resetCode();
            $scope.saveFilingType(item);
        };

        $scope.saveFilingType = function (filingCode) {
            if (system.utilities.isUndefinedOrNullOrEmpty(filingCode.Code)) {
                filingCode.Code = eFileConfigurationService.resetCode();
            }
            if (system.utilities.isUndefinedOrNullOrEmpty(filingCode.DocumentType.Code)) {
                filingCode.DocumentType.Code = eFileConfigurationService.resetCode();
            }
            var data = {
                StateCourtIds: $scope.item.StateCourtIds,
                StateCourtId: $scope.item.StateCourtId,
                CountyId: $scope.item.CountyId,
                FilingType: $scope.item.FilingType,
                EFileTexasConfigurationType: $scope.eFileConfigType,
                FilingCodeConfiguration: filingCode
            };

            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/SaveFilingCodeConfiguration', function (response) {
                if (system.utilities.isSuccess(response)) {
                    filingCode.Saved = true;
                    $timeout(function () {
                        filingCode.Saved = false;
                    }, 5000);
                }
            });
        };
    })
    .directive('eFileConfigFilingType', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel',
                edit: '=',
                filingCode: '=',
                filingTypeTitle: '=',
                eFileConfigType: '=',
                canChangeLookupData: '='
            },
            replace: true,
            controller: 'eFileConfigFilingTypeCtrl',
            templateUrl: function () {
                return '/app/directives/partials/eFileConfigFilingType.tpl.html?' + window.impactVersion;
            }
        }
    });