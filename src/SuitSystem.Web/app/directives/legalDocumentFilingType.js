angular.module('directives.iMPACT')
    .controller('legalDocumentFilingTypeCtrl', function ($scope, flash, $timeout, populateService, eFileConfigurationService) {
        $scope.populateOnFilingCodeChange = function (filingCode) {
            if (filingCode.Code === null) {
                $scope.resetFilingType(filingCode);
            }

            eFileConfigurationService.clearOnFilingTypeCodeChange(filingCode);
            if (system.utilities.isUndefinedOrNullOrEmpty(filingCode.Code)) {
                return;
            }
            var data = {
                StateCourtId: system.utilities.isUndefinedOrNullOrEmpty(filingCode.StateCourt) ? null : filingCode.StateCourt.Id,
                CountyId: filingCode.County.Id,
                CourtCode: filingCode.CourtCode,
                FilingCode: filingCode.Code.Key,
                FilingType: $scope.filingType,
                CodeId: filingCode.Code.CodeId
            };

            populateService.populate($scope, '/EFileTexasCodes/GetDocumentTypes/', data, function (response) {
                filingCode.DocumentType = response;
            });
        };

        $scope.hasFilingTypeError = function (property) {
            return eFileConfigurationService.hasError(property);
        };

        $scope.editForm = function () {
            $scope.edit = true;
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.getFilingType = function (filingCode, documentType) {
            return system.utilities.isUndefinedOrNullOrEmpty(documentType) ? filingCode : filingCode + ' (' + documentType + ')';
        };

        $scope.resetFilingType = function (item) {
            item.Code = eFileConfigurationService.resetCode();
            eFileConfigurationService.clearOnFilingTypeCodeChange(item);
            $scope.saveFilingType(item);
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
                StateCourtIds: [],
                CountyId: filingCode.County.Id,
                FilingType: $scope.filingType.Key,
                EFileTexasConfigurationType: $scope.eFileConfigType,
                FilingCodeConfiguration: filingCode
            };
            if (system.utilities.isNotUndefinedOrNullOrEmpty(filingCode.StateCourt)) {
                data.StateCourtIds.push(filingCode.StateCourt.Id);
            }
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
    .directive('legalDocumentFilingType', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                items: '=ngModel',
                edit: '=',
                id: '=',
                filingTypeTitle: '=',
                filingType: '=',
                eFileConfigType: '=',
                canChangeLookupData: '='
            },
            replace: true,
            controller: 'legalDocumentFilingTypeCtrl',
            templateUrl: function () {
                return '/app/directives/partials/legalDocumentFilingType.tpl.html?' + window.impactVersion;
            }
        }
    });