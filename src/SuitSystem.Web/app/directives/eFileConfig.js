angular.module('directives.iMPACT')
    .controller('eFileConfigCtrl', function ($rootScope, $scope, populateService, eFileConfigurationService) {
        $scope.populateOnCourtChange = function () {
            $scope.item.ConfigChange = true;
            eFileConfigurationService.clearOnCourtCodeChange($scope.item);
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.CourtCode)) {
                return;
            }

            var data = {
                CountyId: $scope.item.CountyId,
                StateCourtId: $scope.item.StateCourtId,
                CourtCode: $scope.item.CourtCode.Code.Key,
                FilingType: $scope.item.FilingType
            };

            populateService.populate($scope, '/EFileTexasCodes/GetFilerTypeCodes/', data, function (filerTypeCodes) {
                $scope.item.FilerType = filerTypeCodes;

                populateService.populate($scope, '/EFileTexasCodes/GetCaseCategories/', data, function (caseCategories) {
                    $scope.item.CaseCategory = caseCategories;
                    $scope.populateOnCaseCategoryCodeChange();
                });
            });
        };

        $scope.configFilerTypeChange = function() {
            $scope.item.ConfigChange = true;
        };

        $scope.populateOnCaseCategoryCodeChange = function () {
            $scope.item.ConfigChange = true;
            eFileConfigurationService.clearOnCaseCategoryCodeChange($scope.item);

            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.CaseCategory.Code)) {
                return;
            }

            var data = {
                CountyId: $scope.item.CountyId,
                StateCourtId: $scope.item.StateCourtId,
                CourtCode: $scope.item.CourtCode.Code.Key,
                CaseCategoryCode: $scope.item.CaseCategory.Code.Key,
                FilingType: $scope.item.FilingType,
                IsSubsequentCourtConfigurationPage: window.location.href.indexOf("configureCourt") > -1
            };

            populateService.populate($scope, '/EFileTexasCodes/GetCaseTypes/', data, function (response) {
                $scope.item.CaseTypes = response;
            });
            if (system.utilities.isUndefinedOrNullOrEmpty($scope.item.StateCourtId)) {
                populateService.populate($scope, '/EFileTexasCodes/GetRemedyTypes/', data, function (remedyTypes) {
                    $scope.item.RemedyType = remedyTypes;

                    populateService.populate($scope, '/EFileTexasCodes/GetDamageAmountTypes/', data, function (damageAmountTypes) {
                        $scope.item.DamageAmountType = damageAmountTypes;
                    });
                });
            }
        };

        $scope.hasConfigError = function (property) {
            return eFileConfigurationService.hasError(property);
        };

        $scope.resetCourtCode = function () {
            $scope.item.CourtCode.Code = eFileConfigurationService.resetCode();
            eFileConfigurationService.clearOnCourtCodeChange($scope.item);
        };

        $scope.resetFilerTypeCode = function () {
            $scope.item.FilerType.Code = eFileConfigurationService.resetCode();
        };

        $scope.resetCaseCategoryCode = function () {
            $scope.item.CaseCategory.Code = eFileConfigurationService.resetCode();
            eFileConfigurationService.clearOnCaseCategoryCodeChange($scope.item);
        };
    })
    .directive('eFileConfig', function () {
        return {
            restrict: 'EA',
            scope: {
                item: '=ngModel',
                edit: '=',
                canChangeLookupData: '=canChangeLookupData'
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/eFileConfig.tpl.html?' + window.impactVersion;
            },
            controller: 'eFileConfigCtrl'
        };
    });