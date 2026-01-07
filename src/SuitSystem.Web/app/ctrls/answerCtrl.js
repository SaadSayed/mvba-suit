(function () {
    var editAnswer = function ($scope, $routeParams, editService, saveService, mapper, deleteService) {
        $scope.caseId = $routeParams.caseId;
        $scope.defendantId = $routeParams.defendantId;

        var url = '/Answers/Edit/' + $routeParams.id;
        $scope.action = 'edit';

        editService.getItem($scope, url, 'Edit Answer');

        $scope.saveAnswer = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AnswerType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AnswerType.SelectedValue)) {
                data.AnswerTypeKey = $scope.item.AnswerType.SelectedValue.Key;
            }

            saveService.updateItemWithDataAndReload($scope, '/Answers/Update', data);
        };

        $scope.deleteAnswer = function () {
            deleteService.deleteItem($scope, '/Answers/Delete', 'suitCase/'+$scope.item.CaseId);
        };
    };
    var newAnswer = function ($scope, $routeParams, editService, saveService, mapper, queryService) {
        $scope.caseId = $routeParams.caseId;
        $scope.defendantId = $routeParams.defendantId;

        var url = '/Answers/New/' + $scope.caseId;

        editService.getItem($scope, url, 'New Answer');

        $scope.saveAnswer = function () {
            var data = saveService.mapItem($scope.item);
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AnswerType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AnswerType.SelectedValue)) {
                data.AnswerTypeKey = $scope.item.AnswerType.SelectedValue.Key;
            }

            saveService.createItemWithData($scope, '/Answers/Save', data, 'answer', function(response) {
                if ($scope.defendantId !== undefined) {
                    return '/answer/' + $scope.caseId + '/' + $scope.defendantId + '/' + response.Id + '/edit';
                }
                return '/answer/' + $scope.caseId + '/' + response.Id + '/edit';
            });
        };

        $scope.getDefendants = function () {
            var answerTypeKeyIsAdLitem = false;
            if (system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AnswerType) && system.utilities.isNotUndefinedOrNullOrEmpty($scope.item.AnswerType.SelectedValue)) {
                answerTypeKeyIsAdLitem = ($scope.item.AnswerType.SelectedValue.Key === "adlitem");
            }
            angular.forEach($scope.item.AnswerDefendants,
                function(value) {
                    value.Selected = answerTypeKeyIsAdLitem;
                });
        };
    };
    angular.module('iMPACT.Controllers')
        .controller('AnswerEditCtrl', editAnswer)
        .controller('AnswerNewCtrl', newAnswer);
})();