(function () {
    var generateReleaseOfLisPendensDocuments = function ($scope, $routeParams, documentSelectionService) {
        $scope.showReturnToSelectDocuments = false;
        $scope.documentGenerationResults = {};
        $scope.caseId = $routeParams.id;

        documentSelectionService.editReleaseOfLisPendens($scope, 'Generate Case Documents');

        $scope.generate = function () {
            documentSelectionService.generate($scope, '/DismissalAndReleaseDocumentGeneration/Generate', 'Case Documents Generation Results');
        };
    };

    var editCaseDocuments = function ($scope, $routeParams, navigate, documentSelectionService) {
        $scope.showReturnToSelectDocuments = true;
        $scope.caseId = $routeParams.id;
        $scope.title = 'Select Case Documents';
        $scope.display = 'select';
        $scope.documentGenerationResults = {};

        $scope.backToSelectDocuments = function () {
            navigate.reload();
        };

        $scope.continue = function () {
            var data = documentSelectionService.getEditData($scope, $scope.caseId);
            documentSelectionService.edit($scope, $scope.displaySelection, data, 'Generate Case Documents');
        };

        $scope.generate = function () {
            var cta = underscore.filter($scope.item.CTAScheduleFor, function (item) {
                return item.Selected;
            });
            $scope.item.CTAScheduleFor = cta;
            documentSelectionService.generate($scope, $scope.generateSelection, 'Case Documents Generation Results');
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('CaseDocumentsCtrl', editCaseDocuments)
        .controller('CaseReleaseOfLisPendensCtrl', generateReleaseOfLisPendensDocuments);
})();