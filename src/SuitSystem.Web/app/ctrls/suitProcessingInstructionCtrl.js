(function () {
    var listSuitProcessingInstructions = function ($scope, editService) {
        $scope.searchFilter = function (suitProcessingInstruction) {
            return listService.searchItem($scope, suitProcessingInstruction);
        };

        $scope.listSuitProcessingInstructions = function () {
            editService.getItem($scope, '/SuitProcessingInstructions/List', 'Suit Processing Instruction List', function(r) {
                $scope.item = r;
                $scope.isGeneralCollapsed = false;
                $scope.isNotesCollapsed = false;
                $scope.isLettersCollapsed = false;
                $scope.isSuitCollapsed = false;
                $scope.isServiceCollapsed = false;
                $scope.isSalesCollapsed = false;
            });
        };

        $scope.listSuitProcessingInstructions();

        $scope.update = function () {
            var id = $scope.item.Jurisdiction.SelectedValue.Key;
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.County) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.County.SelectedValue)) {
                id += "|" + $scope.item.County.SelectedValue.Key;
            }
            var url = '/SuitProcessingInstructions/Edit/' + id;
            editService.getItem($scope, url, 'Suit Processing Instruction', function(r2) {
                $scope.item = r2;
            });
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('SuitProcessingInstructionsCtrl', listSuitProcessingInstructions)
        ;
})();