(function () {
    var editCitation = function ($scope, $routeParams, editService, saveService, mapper, deleteService) {
        $scope.trackerControls = {};
        $scope.defendantId = $routeParams.defendantId;
        $scope.caseId = $routeParams.caseId;

        var url = '/Citations/Edit/' + $routeParams.id;

        editService.getItem($scope, url, 'Edit Citation');

        $scope.saveCitation = function () {
            saveService.updateItemAndReload($scope, '/Citations/Update');
        };

        $scope.deleteCitation = function () {
            deleteService.deleteItem($scope, '/Citations/Delete', 'suitCase/'+$scope.item.CaseId);
        };

        $scope.parseCitationDate = function (date) {
            return system.utilities.parseDate(date);
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('CitationEditCtrl', editCitation);
})();