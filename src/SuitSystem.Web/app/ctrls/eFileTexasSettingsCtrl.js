(function () {
    var editEFilingSettings = function ($scope, $routeParams, editService, saveService) {
        var url = '/EFileTexasSettings/Edit/';
        editService.getItem($scope, url, 'eFiling Settings');


        $scope.saveEFilingSettings = function () {
            saveService.updateItem($scope, '/EFileTexasSettings/Update');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('EFileTexasSettingsCtrl', editEFilingSettings);
})();