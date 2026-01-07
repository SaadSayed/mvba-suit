(function () {
    var editSaleDocuments = function ($scope, $routeParams, flash, title, navigate, queryService, documentSelectionService) {
        $scope.saleId = $routeParams.id;
        $scope.documentSelectionType = "sale";
        $scope.title = 'Select Sale Documents';
        $scope.documentGenerationResults = {};
        $scope.selectAllPotentialClaimants = false;
        $scope.selectAllClaimants = false;

        $scope.backToSelectDocuments = function() {
            navigate.reload();
        };

        $scope.continue = function() {
            var data = documentSelectionService.getEditData($scope, $scope.saleId);
            documentSelectionService.edit($scope, $scope.displaySelection, data, 'Generate Sale Documents');
        };

        $scope.generate = function() {
            documentSelectionService.generate($scope, $scope.generateSelection, 'Sale Documents Generation Results');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('SaleDocumentsCtrl', editSaleDocuments);
})();