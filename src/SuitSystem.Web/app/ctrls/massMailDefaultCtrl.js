(function () {
    var listMassMailDefaults = function ($scope, listService, printService) {
        $scope.searchFilter = function (jurisdiction) {
            return listService.searchItem($scope, jurisdiction);
        };


        $scope.downloadMassMailDefaults = function () {
            printService.downloadDocument($scope, '/MassMailDefaults/GenerateMassMailDefaultCsv', '/MassMailDefaults/DownloadMassMailDefaultCsv', $scope.item);
        };

        listService.getItems($scope, '/MassMailDefaults/List', 'Jurisdiction Defaults');
    };

    var editMassMailDefault = function ($scope, $routeParams, editService, saveService) {
        var url = '/MassMailDefaults/Edit/' + $routeParams.key;
        editService.getItem($scope, url, 'Edit Mass Mail Defaults');

        $scope.updateLetterAddress = function (letterAddress) {
            angular.forEach($scope.item.LetterAddresses, function (value) {
                if (value.Key === letterAddress.Key) {
                    value.Selected = true;
                    $scope.letterAddress = value.Key;
                }
                else {
                    value.Selected = false;
                }
            });
        };

        $scope.updateReturnAddress = function (returnAddress) {
            angular.forEach($scope.item.ReturnAddresses, function (value) {
                if (value.Key === returnAddress.Key) {
                    value.Selected = true;
                    $scope.returnAddress = value.Key;
                }
                else {
                    value.Selected = false;
                }
            });
        };

        $scope.updateLetterPhoneNumber = function (letterPhoneNumber) {
            angular.forEach($scope.item.LetterPhoneNumbers, function (value) {
                if (value.Key === letterPhoneNumber.Key) {
                    value.Selected = true;
                    $scope.letterPhoneNumber = value.Key;
                }
                else {
                    value.Selected = false;
                }
            });
        };


        $scope.saveMassMailInstructions = function () {
            saveService.updateItemAndReload($scope, '/MassMailDefaults/Update');
        };
    };

    angular.module("iMPACT.Controllers")
        .controller("MassMailDefaultEditCtrl", editMassMailDefault)
        .controller("MassMailDefaultsCtrl", listMassMailDefaults);
})();