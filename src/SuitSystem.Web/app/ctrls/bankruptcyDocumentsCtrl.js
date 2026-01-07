(function () {
    var editBankruptcyDocuments = function ($scope, $routeParams, flash, title, navigate, queryService, documentSelectionService) {
        $scope.caseId = $routeParams.id;
        $scope.documentSelectionType = "bankruptcycase";
        $scope.title = 'Select Bankruptcy Documents';
        $scope.display = 'select';
        $scope.documentGenerationResults = {};
        $scope.selectAllPotentialClaimants = false;
        $scope.selectAllClaimants = false;
        $scope.SelectedItemIds = [];

        $scope.backToSelectDocuments = function() {
            navigate.reload();
        };

        $scope.continue = function() {
            var data = documentSelectionService.getEditData($scope, $scope.caseId);
            documentSelectionService.edit($scope, $scope.displaySelection, data, 'Generate Bankruptcy Documents');
        };

        $scope.updateSelectAllClaimants = function(value, claimants) {
            var data = {
                Claimants: []
            };
            if (value) {
                claimants.forEach(function (item) {
                    data.Claimants.push(item.Id);
                });
            }
            $scope.refreshClaimantTracts(data);
        };

        $scope.updateClaimantTracts = function(claimants) {
            var data = {
                Claimants: []
            };
            claimants.filter(function (item) {
                if (item.Selected) {
                    data.Claimants.push(item.Id);
                }
            });
            $scope.refreshClaimantTracts(data);
        };

        $scope.refreshClaimantTracts = function(data) {
            data.ClaimTypes = $scope.item.ClaimTypes;
            queryService.post2($scope, '/BankruptcyDocumentGeneration/GetTracts', data, function (response) {
                $scope.item.ClaimantTracts = response.Tracts;
            });
        };

        $scope.generate = function() {
            documentSelectionService.generate($scope, $scope.generateSelection, 'Bankruptcy Documents Generation Results');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('BankruptcyDocumentsCtrl', editBankruptcyDocuments);
})();