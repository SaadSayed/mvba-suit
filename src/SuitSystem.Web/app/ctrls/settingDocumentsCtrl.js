(function () {
    var editSettingDocuments = function ($scope, $routeParams, flash, title, navigate, queryService, documentSelectionService) {
        $scope.settingId = $routeParams.id;
        $scope.documentSelectionType = "setting";
        $scope.title = 'Select Setting Documents';
        $scope.documentGenerationResults = {};

        $scope.backToSelectDocuments = function() {
            navigate.reload();
        };

        $scope.continue = function() {
            var data = documentSelectionService.getEditData($scope, $scope.settingId);
            documentSelectionService.edit($scope, $scope.displaySelection, data, 'Generate Setting Documents');
        };

        $scope.generate = function() {
            documentSelectionService.generate($scope, $scope.generateSelection, 'Setting Documents Generation Results');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('SettingDocumentsCtrl', editSettingDocuments);
})();