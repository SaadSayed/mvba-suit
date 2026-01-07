(function () {
    var generateReleaseOfLisPendensDocuments = function ($scope, $routeParams, documentSelectionService) {
        $scope.showReturnToSelectDocuments = false;
        $scope.documentGenerationResults = {};
        $scope.workingSetId = $routeParams.workingSetId;

        documentSelectionService.editReleaseOfLisPendens($scope, 'Generate Working Set Documents');

        $scope.generate = function () {
            documentSelectionService.generate($scope, '/DismissalAndReleaseDocumentGeneration/Generate', 'Case Documents Generation Results');
        };
    };

    var editCaseSetDocuments = function ($scope, $routeParams, navigate, documentSelectionService ) {
        $scope.showReturnToSelectDocuments = true;
        $scope.workingSetId = $routeParams.workingSetId;
        $scope.caseSetId = $routeParams.id;
        $scope.documentSelectionType = "caseset";
        $scope.title = 'Select Working Set Documents';
        $scope.display = 'select';
        $scope.documentGenerationResults = {};

        $scope.backToSelectDocuments = function() {
            navigate.reload();
        };

        $scope.continue = function() {
            var data = documentSelectionService.getEditData($scope, $scope.workingSetId);
            data.ReferenceId = $scope.caseSetId;
            documentSelectionService.edit($scope, $scope.displaySelection, data, 'Generate Working Set Documents');
        };

        $scope.generate = function() {
            documentSelectionService.generate($scope, $scope.generateSelection, 'Working Set Documents Generation Results');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('CaseSetDocumentsCtrl', editCaseSetDocuments)
        .controller('CaseSetReleaseOfLisPendensCtrl', generateReleaseOfLisPendensDocuments);
})();