angular.module('directives.iMPACT')
    .controller('eFileConfigCustomCtrl', function ($scope, flash, mapper, eFileConfigurationService) {

        eFileConfigurationService.hasDefaultSettings($scope);

        $scope.editForm = function () {
            $scope.edit = true;
        };

        $scope.closeForm = function () {
            $scope.edit = false;
        };

        $scope.saveForm = function () {
            var data = mapper.formatServerSentData($scope.item);
            data.SuitPartyType = {};
            data.SuitFilingType = {};
            data.TaxWarrantPartyType = {};
            data.TaxWarrantFilingType = {};

            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/SaveEFilingConfiguration', function (response) {
                $scope.item = response.EFilingConfiguration;
                $scope.item.ConfigChange = false;
                flash.onEvent(response.Alert);
            });
        };

        $scope.pasteForm = function () {
            var data = {
                CountyId: $scope.item.CountyId,
                StateCourtIds: $scope.item.StateCourtIds,
                FilingType: $scope.item.FilingType,
                ConfigureCourts: $scope.item.ConfigureCourts
            };
            eFileConfigurationService.updateConfiguration($scope, data, '/EFilingConfigurations/PasteEFilingConfiguration', function (response) {
                $scope.item = response;
                $scope.item.ConfigChange = false;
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
    .directive('eFileConfigCustom', function () {
        return {
            restrict: 'EA',
            require: 'ngModel',
            scope: {
                item: '=ngModel',
                edit: '=edit',
                canChangeLookupData: '=',
                showConfig: '=',
                showEnableEFile: '=',
                showDamageTypes: '='
            },
            replace: true,
            templateUrl: function() {
                return '/app/directives/partials/eFileConfigCustom.tpl.html?' + window.impactVersion;
            },
            controller: 'eFileConfigCustomCtrl'
        };
    });